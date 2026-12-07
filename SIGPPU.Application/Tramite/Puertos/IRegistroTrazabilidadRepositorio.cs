using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite.Puertos;

public interface IRegistroTrazabilidadRepositorio
{
    void Agregar(RegistroTrazabilidad registro);

    Task<IReadOnlyList<RegistroTrazabilidad>> ListarPorExpedienteAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default);
}
