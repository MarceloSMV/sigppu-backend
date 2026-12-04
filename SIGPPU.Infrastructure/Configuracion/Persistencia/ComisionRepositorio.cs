using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class ComisionRepositorio(SigppuDbContext contexto) : IComisionRepositorio
{
    public Task<Comision?> BuscarVigenteAsync(CancellationToken cancelacion = default) =>
        contexto.Comisiones
            .Include(c => c.Integrantes)
            .FirstOrDefaultAsync(c => c.Vigente, cancelacion);

    public async Task AgregarAsync(Comision comision, CancellationToken cancelacion = default) =>
        await contexto.Comisiones.AddAsync(comision, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
