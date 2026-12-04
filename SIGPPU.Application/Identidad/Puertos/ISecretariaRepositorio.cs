using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface ISecretariaRepositorio
{
    Task<Secretaria?> BuscarPorCorreoAsync(string correo, CancellationToken cancelacion = default);

    Task<Secretaria?> BuscarPorCodigoAsync(string codigoSecretaria, CancellationToken cancelacion = default);

    Task<Secretaria?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default);

    Task AgregarAsync(Secretaria secretaria, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
