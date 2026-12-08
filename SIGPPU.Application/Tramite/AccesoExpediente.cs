using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// RN-15: autorizacion por recurso. La regla la decide el agregado (Expediente.EsVisiblePara, PerteneceA,
// EsDocenteEvaluador); aqui solo se carga el expediente y, si el usuario no tiene acceso, "no existe" (404).
internal static class AccesoExpediente
{
    // Lectura: su estudiante, Secretaria, presidente y el docente que lo tiene o tuvo asignado.
    public static Task<Expediente> ObtenerVisibleAsync(
        IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, ExpedienteId expedienteId, CancellationToken cancelacion) =>
        ObtenerAsync(expedientes, expedienteId, e => e.EsVisiblePara(usuarioActual.Id, usuarioActual.Rol), cancelacion);

    // Acciones del estudiante sobre su propio expediente.
    public static Task<Expediente> ObtenerDelEstudianteAsync(
        IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, ExpedienteId expedienteId, CancellationToken cancelacion) =>
        ObtenerAsync(expedientes, expedienteId, e => e.PerteneceA(usuarioActual.Id), cancelacion);

    // Acciones del docente evaluador (el que lo tiene asignado ahora).
    public static Task<Expediente> ObtenerDelDocenteEvaluadorAsync(
        IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, ExpedienteId expedienteId, CancellationToken cancelacion) =>
        ObtenerAsync(expedientes, expedienteId, e => e.EsDocenteEvaluador(usuarioActual.Id), cancelacion);

    private static async Task<Expediente> ObtenerAsync(
        IExpedienteRepositorio expedientes, ExpedienteId expedienteId, Func<Expediente, bool> tieneAcceso, CancellationToken cancelacion)
    {
        var expediente = await expedientes.BuscarPorIdAsync(expedienteId, cancelacion);
        return expediente is not null && tieneAcceso(expediente)
            ? expediente
            : throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
    }
}
