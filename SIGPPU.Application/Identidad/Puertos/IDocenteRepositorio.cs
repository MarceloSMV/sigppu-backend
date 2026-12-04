using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface IDocenteRepositorio
{
    Task<Docente?> BuscarPorCorreoAsync(string correo, CancellationToken cancelacion = default);

    Task<Docente?> BuscarPorCodigoAsync(string codigoDocente, CancellationToken cancelacion = default);

    Task<Docente?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default);

    Task AgregarAsync(Docente docente, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
