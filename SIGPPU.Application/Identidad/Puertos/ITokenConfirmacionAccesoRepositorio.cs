using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface ITokenConfirmacionAccesoRepositorio
{
    Task<TokenConfirmacionAcceso?> BuscarPorIdAsync(TokenConfirmacionAccesoId id, CancellationToken cancelacion = default);

    Task AgregarAsync(TokenConfirmacionAcceso token, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
