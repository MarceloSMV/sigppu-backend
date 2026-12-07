using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Prerrevision.Persistencia;

public class PrerrevisionRepositorio(SigppuDbContext contexto) : IPrerrevisionRepositorio
{
    public async Task<Domain.Prerrevision.Prerrevision?> BuscarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default)
    {
        var prerrevisiones = await contexto.Prerrevisiones.ToListAsync(cancelacion);
        return prerrevisiones.LastOrDefault(p => p.VersionInformeId == versionId);
    }

    public async Task EliminarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default)
    {
        var prerrevisiones = await contexto.Prerrevisiones.ToListAsync(cancelacion);
        contexto.Prerrevisiones.RemoveRange(prerrevisiones.Where(p => p.VersionInformeId == versionId));
    }

    public async Task AgregarAsync(Domain.Prerrevision.Prerrevision prerrevision, CancellationToken cancelacion = default) =>
        await contexto.Prerrevisiones.AddAsync(prerrevision, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => contexto.SaveChangesAsync(cancelacion);
}
