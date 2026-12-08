using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class ConsultarExpedientesCasoUso(IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, IConsultaUsuarios usuarios)
{
    // Cambio #47: el estudiante no ve el resultado de la comision hasta que la Secretaria le notifica la devolucion.
    private EstadoExpediente EstadoVisible(Expediente expediente) =>
        ResultadoAunNoNotificado.OcultarAlEstudiante(expediente, usuarioActual.Rol)
            ? EstadoExpediente.EnVerificacionPresidente
            : expediente.Estado;

    public async Task<IReadOnlyList<ExpedienteResumenDto>> ListarVisiblesAsync(CancellationToken cancelacion = default)
    {
        var visibles = usuarioActual.Rol switch
        {
            Rol.Estudiante => await expedientes.ListarDelEstudianteAsync(usuarioActual.Id, cancelacion),
            Rol.Docente => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.DocenteAsignadoId == usuarioActual.Id)
                .ToList(),
            // Secretaria ve tambien los devueltos por incompletos (Borrador que ya se presento alguna vez), para su
            // vista "Todos"; un Borrador que nunca se envio no le concierne.
            Rol.Secretaria => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.Estado != EstadoExpediente.Borrador || e.FechaPresentacion is not null)
                .ToList(),
            // Un expediente en Borrador aun no esta en manos de la comision: no se lista.
            _ => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.Estado != EstadoExpediente.Borrador)
                .ToList(),
        };

        // Codigo y nombre del estudiante para buscar en las bandejas (contrato publicado de Identidad, una consulta por estudiante).
        var estudiantes = new Dictionary<UsuarioId, UsuarioResumenDto?>();
        foreach (var estudianteId in visibles.Select(e => e.EstudianteId).Distinct())
        {
            estudiantes[estudianteId] = await usuarios.ObtenerAsync(estudianteId, cancelacion);
        }

        return visibles
            .Select(e => new ExpedienteResumenDto(
                e.Id.Valor, EstadoVisible(e), e.EsReiterativo, e.FechaRegistro, e.FechaPresentacion,
                estudiantes[e.EstudianteId]?.Codigo, estudiantes[e.EstudianteId]?.Nombres, e.DevolucionPorNotificar))
            .ToList();
    }

    public async Task<ExpedienteDetalleDto> ConsultarAsync(ExpedienteId id, CancellationToken cancelacion = default)
    {
        var expediente = await expedientes.BuscarPorIdAsync(id, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");

        var tieneAcceso = usuarioActual.Rol switch
        {
            Rol.Estudiante => expediente.EstudianteId == usuarioActual.Id,
            Rol.Secretaria or Rol.Presidente => true,
            Rol.Docente => expediente.DocenteAsignadoId == usuarioActual.Id
                || expediente.Asignaciones.Any(a => a.DocenteId == usuarioActual.Id),
            _ => false,
        };

        if (!tieneAcceso)
        {
            throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
        }

        var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
        var docenteVisible = DocenteVisible(expediente);
        var docente = docenteVisible is { } docenteId ? await usuarios.ObtenerAsync(docenteId, cancelacion) : null;
        return new ExpedienteDetalleDto(
            expediente.Id.Valor,
            EstadoVisible(expediente),
            expediente.EsReiterativo,
            expediente.FechaRegistro,
            expediente.FechaPresentacion,
            expediente.Documentos.Select(d => new DocumentoExpedienteDto(d.Id.Valor, d.Tipo, d.NombreOriginal, d.TamanoBytes, d.FechaCarga)).ToList(),
            expediente.Informe?.Numero ?? 0,
            estudiante?.Codigo,
            estudiante?.Nombres,
            expediente.DevolucionPorNotificar,
            usuarioActual.Rol == Rol.Estudiante ? null : docenteVisible?.Valor,
            docente?.Nombres);
    }

    // Cambio #49: la Secretaria y el presidente siempre ven al docente evaluador (el presidente lo necesita para
    // reasignar). El estudiante lo ve solo mientras corrige tras la notificacion de la devolucion: es a quien volvera su
    // version corregida. El docente no lo necesita (es el mismo).
    private UsuarioId? DocenteVisible(Expediente expediente) => usuarioActual.Rol switch
    {
        Rol.Secretaria or Rol.Presidente => expediente.DocenteAsignadoId,
        Rol.Estudiante when expediente.Estado == EstadoExpediente.Observado && !expediente.DevolucionPorNotificar =>
            expediente.DocenteAsignadoId,
        _ => null,
    };
}

// Mientras la Secretaria no notifica la devolucion (Observado con la devolucion por notificar), el estudiante sigue
// viendo su expediente en verificacion por la comision: sin el estado Observado ni su registro en el historial
// (cambio #47). Las observaciones tampoco le llegan (EvaluacionesVisibles).
internal static class ResultadoAunNoNotificado
{
    public static bool OcultarAlEstudiante(Expediente expediente, Rol rol) =>
        rol == Rol.Estudiante && expediente.Estado == EstadoExpediente.Observado && expediente.DevolucionPorNotificar;
}
