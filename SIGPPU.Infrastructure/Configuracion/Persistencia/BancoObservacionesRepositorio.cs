using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class BancoObservacionesRepositorio(SigppuDbContext contexto) : IBancoObservacionesRepositorio
{
    public Task<BancoObservaciones?> BuscarVigenteAsync(CancellationToken cancelacion = default) =>
        contexto.BancosObservaciones
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.Vigente, cancelacion);

    public async Task AgregarAsync(BancoObservaciones banco, CancellationToken cancelacion = default) =>
        await contexto.BancosObservaciones.AddAsync(banco, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
