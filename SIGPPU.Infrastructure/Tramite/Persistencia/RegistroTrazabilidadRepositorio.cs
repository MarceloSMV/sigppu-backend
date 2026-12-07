using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Tramite.Persistencia;

public class RegistroTrazabilidadRepositorio(SigppuDbContext contexto) : IRegistroTrazabilidadRepositorio
{
    public void Agregar(RegistroTrazabilidad registro) => contexto.RegistrosTrazabilidad.Add(registro);

    public async Task<IReadOnlyList<RegistroTrazabilidad>> ListarPorExpedienteAsync(
        ExpedienteId expedienteId, CancellationToken cancelacion = default) =>
        await contexto.RegistrosTrazabilidad
            .Where(r => r.ExpedienteId == expedienteId)
            .OrderBy(r => r.FechaHora)
            .ThenBy(r => EF.Property<int>(r, RegistroTrazabilidadConfiguracion.Secuencia))
            .ToListAsync(cancelacion);
}
