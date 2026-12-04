using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface ITokenRecuperacionRepositorio
{
    Task<TokenRecuperacion?> BuscarPorIdAsync(TokenRecuperacionId id, CancellationToken cancelacion = default);

    Task AgregarAsync(TokenRecuperacion token, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
