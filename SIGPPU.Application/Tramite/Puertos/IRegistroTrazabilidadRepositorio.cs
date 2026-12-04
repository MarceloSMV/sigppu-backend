using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite.Puertos;

public interface IRegistroTrazabilidadRepositorio
{
    Task<IReadOnlyList<RegistroTrazabilidad>> ListarPorExpedienteAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default);
}
