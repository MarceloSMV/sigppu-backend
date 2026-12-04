using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

internal static class ObtenerExpedienteAsync
{
    public static async Task<Expediente> EjecutarAsync(
        IExpedienteRepositorio expedientes, ExpedienteId id, CancellationToken cancelacion) =>
        await expedientes.BuscarPorIdAsync(id, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
}
