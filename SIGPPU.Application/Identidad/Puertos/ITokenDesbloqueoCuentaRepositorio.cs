using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface ITokenDesbloqueoCuentaRepositorio
{
    Task<TokenDesbloqueoCuenta?> BuscarPorIdAsync(TokenDesbloqueoCuentaId id, CancellationToken cancelacion = default);

    Task AgregarAsync(TokenDesbloqueoCuenta token, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
