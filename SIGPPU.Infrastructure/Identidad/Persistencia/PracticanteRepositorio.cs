using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class PracticanteRepositorio(SigppuDbContext contexto) : IPracticanteRepositorio
{
    public Task<Practicante?> BuscarPorCodigoAsync(string codigoEstudiante, CancellationToken cancelacion = default) =>
        contexto.Practicantes.FirstOrDefaultAsync(p => p.CodigoEstudiante == codigoEstudiante, cancelacion);

    public Task<Practicante?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default) =>
        contexto.Practicantes.FirstOrDefaultAsync(p => p.Id == id, cancelacion);

    public async Task AgregarAsync(Practicante practicante, CancellationToken cancelacion = default) =>
        await contexto.Practicantes.AddAsync(practicante, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
