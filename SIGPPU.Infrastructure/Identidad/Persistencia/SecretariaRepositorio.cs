using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class SecretariaRepositorio(SigppuDbContext contexto) : ISecretariaRepositorio
{
    public Task<Secretaria?> BuscarPorCodigoAsync(string codigoSecretaria, CancellationToken cancelacion = default) =>
        contexto.Secretarias.FirstOrDefaultAsync(s => s.CodigoSecretaria == codigoSecretaria, cancelacion);

    public Task<Secretaria?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default) =>
        contexto.Secretarias.FirstOrDefaultAsync(s => s.Id == id, cancelacion);

    public async Task<IReadOnlyList<Secretaria>> ListarActivasAsync(CancellationToken cancelacion = default) =>
        await contexto.Secretarias.Where(s => s.Activo).ToListAsync(cancelacion);

    public async Task AgregarAsync(Secretaria secretaria, CancellationToken cancelacion = default) =>
        await contexto.Secretarias.AddAsync(secretaria, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
