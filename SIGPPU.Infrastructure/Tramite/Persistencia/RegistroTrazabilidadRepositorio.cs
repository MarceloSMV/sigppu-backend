using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Tramite.Persistencia;

public class RegistroTrazabilidadRepositorio(SigppuDbContext contexto) : IRegistroTrazabilidadRepositorio
{
    public async Task<IReadOnlyList<RegistroTrazabilidad>> ListarPorExpedienteAsync(
        ExpedienteId expedienteId, CancellationToken cancelacion = default) =>
        await contexto.RegistrosTrazabilidad
            .Where(r => r.ExpedienteId == expedienteId)
            .OrderBy(r => r.FechaHora)
            .ToListAsync(cancelacion);
}
