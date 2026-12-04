using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class TokenRecuperacionRepositorio(SigppuDbContext contexto) : ITokenRecuperacionRepositorio
{
    public Task<TokenRecuperacion?> BuscarPorIdAsync(TokenRecuperacionId id, CancellationToken cancelacion = default) =>
        contexto.TokensRecuperacion.FirstOrDefaultAsync(t => t.Id == id, cancelacion);

    public async Task AgregarAsync(TokenRecuperacion token, CancellationToken cancelacion = default) =>
        await contexto.TokensRecuperacion.AddAsync(token, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
