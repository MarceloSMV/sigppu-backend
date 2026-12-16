using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

internal static class AccesoExpediente
{
    public static Task<Expediente> ObtenerVisibleAsync(
        IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, ExpedienteId expedienteId, CancellationToken cancelacion) =>
        ObtenerAsync(expedientes, expedienteId, e => e.EsVisiblePara(usuarioActual.Id, usuarioActual.Rol), cancelacion);

    public static Task<Expediente> ObtenerDelEstudianteAsync(
        IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, ExpedienteId expedienteId, CancellationToken cancelacion) =>
        ObtenerAsync(expedientes, expedienteId, e => e.PerteneceA(usuarioActual.Id), cancelacion);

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
