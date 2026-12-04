using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class TokenConfirmacionAccesoRepositorio(SigppuDbContext contexto) : ITokenConfirmacionAccesoRepositorio
{
    public Task<TokenConfirmacionAcceso?> BuscarPorIdAsync(TokenConfirmacionAccesoId id, CancellationToken cancelacion = default) =>
        contexto.TokensConfirmacionAcceso.FirstOrDefaultAsync(t => t.Id == id, cancelacion);

    public async Task AgregarAsync(TokenConfirmacionAcceso token, CancellationToken cancelacion = default) =>
        await contexto.TokensConfirmacionAcceso.AddAsync(token, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
