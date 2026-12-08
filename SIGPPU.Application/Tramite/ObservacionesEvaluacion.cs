using SIGPPU.Domain.Comun;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record ResultadoPuntoEvaluadoDto(
    Guid PuntoEstructuraId,
    string PuntoCodigo,
    string PuntoTitulo,
    ResultadoPuntoValor Resultado,
    string? Justificacion,
    bool AsistidoPorIA,
    RevisionIAPunto RevisionIA = RevisionIAPunto.Seccion);

// Numero: orden de emision (1 = la primera evaluacion del expediente).
public record InformeEvaluacionDto(
    Guid Id,
    int Numero,
    string Docente,
    DateTime FechaEmision,
    ResultadoEvaluacion Resultado,
    EstadoVerificacion EstadoVerificacion,
    string? MotivoDevolucion,
    DateTime? FechaVerificacion,
    IReadOnlyList<ResultadoPuntoEvaluadoDto> Puntos,
    // Informe del docente: de aprobacion (cambio #45) o de observaciones (cambio #55).
    string? InformeDocenteNombre = null,
    long? InformeDocenteTamanoBytes = null);

// Que evaluaciones ve cada rol (RN-10 y RN-15). La comision y la Secretaria ven todas, tambien las que el presidente
// devolvio al docente. El estudiante solo ve las verificadas por el presidente, y la ultima observada recien cuando
// la Secretaria le notifico la devolucion: antes el resultado aun no le llega formalmente.
internal static class EvaluacionesVisibles
{
    public static IReadOnlyList<InformeEvaluacion> Para(Expediente expediente, Rol rol)
    {
        var todas = expediente.InformesEvaluacion.OrderBy(i => i.FechaEmision).ToList();
        if (rol != Rol.Estudiante)
        {
            return todas;
        }

        var vigente = expediente.InformeEvaluacionVigente;
        return todas
            .Where(i => i.EstadoVerificacion == EstadoVerificacion.Aceptado)
            .Where(i => !(i == vigente && expediente.DevolucionPorNotificar))
            .ToList();
    }
}

// Informes de evaluacion del expediente con cada punto y el comentario del evaluador (cambios #41 y #43).
public class ConsultarEvaluacionesCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IConsultaUsuarios usuarios,
    IUsuarioActual usuarioActual)
{
    public async Task<IReadOnlyList<InformeEvaluacionDto>> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        var todas = expediente.InformesEvaluacion.OrderBy(i => i.FechaEmision).ToList();
        var visibles = EvaluacionesVisibles.Para(expediente, usuarioActual.Rol);
        if (visibles.Count == 0)
        {
            return [];
        }

        // Puntos de todas las versiones de la guia: una evaluacion antigua cita los de la guia con la que se hizo.
        var puntos = (await configuracion.ObtenerPuntosEstructuraTodasLasGuiasAsync(cancelacion)).ToDictionary(p => p.Id.Valor);
        var docentes = new Dictionary<UsuarioId, string>();
        foreach (var docenteId in visibles.Select(i => i.DocenteId).Distinct())
        {
            docentes[docenteId] = (await usuarios.ObtenerAsync(docenteId, cancelacion))?.Nombres ?? "Docente";
        }

        return visibles
            .Select(informe => new InformeEvaluacionDto(
                informe.Id.Valor,
                todas.IndexOf(informe) + 1,
                docentes[informe.DocenteId],
                informe.FechaEmision,
                informe.Resultado,
                informe.EstadoVerificacion,
                informe.MotivoDevolucion,
                informe.FechaVerificacion,
                informe.Resultados
                    .Select(r =>
                    {
                        var punto = puntos.GetValueOrDefault(r.PuntoEstructuraId.Valor);
                        return new ResultadoPuntoEvaluadoDto(
                            r.PuntoEstructuraId.Valor,
                            punto?.Codigo ?? "?",
                            punto?.Titulo ?? "Punto que ya no está en la guía",
                            r.Resultado,
                            r.Justificacion,
                            r.AsistidoPorIA,
                            punto?.RevisionIA ?? RevisionIAPunto.Seccion);
                    })
                    .OrderBy(r => puntos.GetValueOrDefault(r.PuntoEstructuraId)?.Orden ?? int.MaxValue)
                    .ToList(),
                informe.InformeDocente?.NombreOriginal,
                informe.InformeDocente?.TamanoBytes))
            .OrderByDescending(i => i.Numero)
            .ToList();
    }
}

// El informe vigente del estudiante con las observaciones de una evaluacion como comentarios de Word, en el titulo
// de cada seccion observada (cambio #41). Sin evaluacionId se usa la mas reciente que el usuario puede ver y que
// tenga puntos observados. Si el estudiante ya subio la version corregida, las observaciones anteriores se ponen
// sobre ella: asi el docente comprueba que cada una se corrigio.
public class InformeConObservacionesCasoUso(
    ConsultarEvaluacionesCasoUso consultar,
    IExpedienteRepositorio expedientes,
    IAlmacenArchivos almacen,
    IAnotadorObservaciones anotador,
    IUsuarioActual usuarioActual)
{
    private const string TipoDocx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    public async Task<ArchivoExpedienteDto> EjecutarAsync(ExpedienteId expedienteId, Guid? evaluacionId, CancellationToken cancelacion = default)
    {
        var evaluaciones = await consultar.EjecutarAsync(expedienteId, cancelacion);
        var evaluacion = evaluacionId is { } id
            ? evaluaciones.FirstOrDefault(e => e.Id == id)
            : evaluaciones.FirstOrDefault(e => e.Puntos.Any(p => p.Resultado == ResultadoPuntoValor.Observado));
        if (evaluacion is null)
        {
            throw new ExcepcionRecursoNoEncontrado("No hay observaciones de la comisión para mostrar.");
        }

        var expediente = await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        var informe = expediente.Informe ?? throw new ExcepcionRecursoNoEncontrado("El expediente aun no tiene informe.");

        var observados = evaluacion.Puntos.Where(p => p.Resultado == ResultadoPuntoValor.Observado).ToList();
        var observaciones = observados
            .Select(p => new ObservacionEnInforme(
                EncabezadosPunto.De(p.PuntoCodigo, p.PuntoTitulo, p.RevisionIA),
                $"{p.PuntoCodigo} - {p.PuntoTitulo}",
                [$"Observación ({p.PuntoCodigo} - {p.PuntoTitulo}): {p.Justificacion}"],
                p.RevisionIA switch
                {
                    RevisionIAPunto.DocumentoCompleto => UbicacionObservacion.General,
                    RevisionIAPunto.Caratula => UbicacionObservacion.Caratula,
                    _ => UbicacionObservacion.Seccion,
                }))
            .ToList();
        var general = $"Evaluación {evaluacion.Numero} de la comisión ({evaluacion.FechaEmision:dd/MM/yyyy}): " +
            (observados.Count == 0 ? "sin observaciones." : $"{observados.Count} punto(s) observado(s), comentados en cada sección.");

        await using var original = await almacen.AbrirAsync(informe.ClaveArchivo, cancelacion);
        var anotado = anotador.Anotar(original, general, observaciones);
        return new ArchivoExpedienteDto(
            new MemoryStream(anotado), $"informe-entrega-{informe.Numero}-observaciones-evaluacion-{evaluacion.Numero}.docx", TipoDocx);
    }
}
