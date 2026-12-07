using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Application.Notificaciones.Contratos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

// Datos del padron para el panel de habilitacion. MotivoNoHabilitable: por que no se puede agregar (null = se puede).
public record EstudianteParaHabilitarDto(
    string Codigo,
    string Nombres,
    string Apellidos,
    string? Correo,
    string Carrera,
    int Ciclo,
    int Creditos,
    bool Matriculado,
    bool CumpleRequisitos,
    string? EstadoEnSigppu,
    string? MotivoNoHabilitable);

public record HabilitarEstudiantesPeticion(IReadOnlyList<string> Codigos);

public record EstudianteHabilitadoDto(string Codigo, string NombreCompleto);

// Cambio #46: el tramite empieza con el FUTD que el estudiante presenta a la Secretaria de la Escuela (no queda en el
// expediente). La Secretaria busca al estudiante en el padron de la universidad, lo agrega a una lista y habilita a
// todos a la vez: cada uno queda en la tabla de SIGPPU sin contrasena y recibe un correo para registrarse.
public class HabilitacionEstudiantesCasosUso(
    IRepositorioEstudiantesUniversidad universidad,
    IPracticanteRepositorio practicantes,
    IConsultaConfiguracion configuracion,
    IBandejaSalida bandeja,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task<EstudianteParaHabilitarDto?> BuscarAsync(string codigo, CancellationToken cancelacion = default)
    {
        var codigoLimpio = codigo.Trim();
        if (codigoLimpio.Length == 0)
        {
            return null;
        }

        var datos = await universidad.BuscarPorCodigoAsync(codigoLimpio, cancelacion);
        if (datos is null)
        {
            return null;
        }

        var parametros = await ParametrosAsync(cancelacion);
        var existente = await practicantes.BuscarPorCodigoAsync(datos.Codigo, cancelacion);
        return new EstudianteParaHabilitarDto(
            datos.Codigo,
            datos.Nombres,
            $"{datos.ApellidoPaterno} {datos.ApellidoMaterno}".Trim(),
            datos.Correo,
            datos.Carrera,
            datos.CicloActual,
            datos.CreditosAprobados,
            datos.Activo,
            CumpleRequisitos(datos, parametros),
            existente is null ? null : DescribirEstado(existente),
            MotivoNoHabilitable(datos, parametros, existente));
    }

    // Todo o nada: si alguno ya no se puede habilitar (otra persona lo habilito, cambio en el padron), no se habilita
    // a ninguno y se indica cual. Los correos se encolan en la misma transaccion (bandeja de salida).
    public async Task<IReadOnlyList<EstudianteHabilitadoDto>> HabilitarAsync(HabilitarEstudiantesPeticion peticion, CancellationToken cancelacion = default)
    {
        var codigos = peticion.Codigos.Select(c => c.Trim()).Where(c => c.Length > 0).Distinct().ToList();
        if (codigos.Count == 0)
        {
            throw new ExcepcionDominio("Agrega al menos un estudiante a la lista.");
        }

        var parametros = await ParametrosAsync(cancelacion);
        var habilitados = new List<(Practicante Practicante, EstudianteUniversidadDto Datos)>();
        foreach (var codigo in codigos)
        {
            var datos = await universidad.BuscarPorCodigoAsync(codigo, cancelacion)
                ?? throw new ExcepcionDominio($"{codigo}: no existe en el padrón de la universidad.");
            var motivo = MotivoNoHabilitable(datos, parametros, await practicantes.BuscarPorCodigoAsync(codigo, cancelacion));
            if (motivo is not null)
            {
                throw new ExcepcionDominio($"{codigo} ({datos.NombreCompleto}): {motivo}");
            }

            habilitados.Add((
                Practicante.Habilitar(datos.Codigo, datos.Correo!, datos.CicloActual, datos.CreditosAprobados, usuarioActual.Id, reloj.UtcAhora),
                datos));
        }

        foreach (var (practicante, datos) in habilitados)
        {
            await practicantes.AgregarAsync(practicante, cancelacion);
            bandeja.Encolar(
                practicante.Correo.Valor,
                "SIGPPU: tu trámite de prácticas fue habilitado",
                $"Hola, {datos.Nombres}. La Secretaría de la Escuela recibió tu FUTD y habilitó tu trámite de prácticas " +
                "preprofesionales en SIGPPU.\n\nIngresa a SIGPPU y elige \"Registrarse\" con tu código de estudiante " +
                $"({datos.Codigo}): te enviaremos un código de verificación a este correo para que crees tu contraseña.");
        }

        await practicantes.GuardarCambiosAsync(cancelacion);
        return habilitados.Select(h => new EstudianteHabilitadoDto(h.Datos.Codigo, h.Datos.NombreCompleto)).ToList();
    }

    private async Task<ParametrosTramiteDto> ParametrosAsync(CancellationToken cancelacion) =>
        await configuracion.ObtenerParametrosAsync(cancelacion) ?? throw new ExcepcionDominio("No hay parametros configurados.");

    // RN-17: ciclo superior al minimo y creditos aprobados suficientes.
    private static bool CumpleRequisitos(EstudianteUniversidadDto datos, ParametrosTramiteDto parametros) =>
        datos.CicloActual > parametros.CicloMinimo && datos.CreditosAprobados >= parametros.CreditosMinimos;

    private static string? MotivoNoHabilitable(EstudianteUniversidadDto datos, ParametrosTramiteDto parametros, Practicante? existente)
    {
        if (existente is not null)
        {
            return $"ya figura en SIGPPU ({DescribirEstado(existente).ToLowerInvariant()}).";
        }

        if (!datos.Activo)
        {
            return "no está matriculado en el periodo actual.";
        }

        if (!CumpleRequisitos(datos, parametros))
        {
            return $"no cumple los requisitos mínimos (RN-17): ciclo superior a {parametros.CicloMinimo} y al menos " +
                   $"{parametros.CreditosMinimos} créditos aprobados.";
        }

        return string.IsNullOrWhiteSpace(datos.Correo) ? "la universidad no tiene registrado su correo." : null;
    }

    private static string DescribirEstado(Practicante practicante) => practicante.EstadoCuenta switch
    {
        EstadoCuenta.Habilitada => "Habilitado, aún no se registra",
        EstadoCuenta.PendienteVerificacion => "Registro en curso",
        EstadoCuenta.Activa => "Registrado",
        _ => "Cuenta bloqueada",
    };
}
