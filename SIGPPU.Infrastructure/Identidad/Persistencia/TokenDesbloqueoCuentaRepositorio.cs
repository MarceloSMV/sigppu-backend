using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class TokenDesbloqueoCuentaRepositorio(SigppuDbContext contexto) : ITokenDesbloqueoCuentaRepositorio
{
    public Task<TokenDesbloqueoCuenta?> BuscarPorIdAsync(TokenDesbloqueoCuentaId id, CancellationToken cancelacion = default) =>
        contexto.TokensDesbloqueoCuenta.FirstOrDefaultAsync(t => t.Id == id, cancelacion);

    public async Task AgregarAsync(TokenDesbloqueoCuenta token, CancellationToken cancelacion = default) =>
        await contexto.TokensDesbloqueoCuenta.AddAsync(token, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
