using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class GuiaRepositorio(SigppuDbContext contexto) : IGuiaRepositorio
{
    public Task<GuiaInforme?> BuscarVigenteAsync(CancellationToken cancelacion = default) =>
        contexto.GuiasInforme
            .Include(g => g.Puntos)
            .Include(g => g.Reglas)
            .FirstOrDefaultAsync(g => g.Vigente, cancelacion);

    public async Task<IReadOnlyList<GuiaInforme>> ListarAsync(CancellationToken cancelacion = default) =>
        await contexto.GuiasInforme.Include(g => g.Puntos).AsNoTracking().ToListAsync(cancelacion);

    public async Task AgregarAsync(GuiaInforme guia, CancellationToken cancelacion = default) =>
        await contexto.GuiasInforme.AddAsync(guia, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
