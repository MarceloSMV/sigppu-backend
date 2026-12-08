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
}
