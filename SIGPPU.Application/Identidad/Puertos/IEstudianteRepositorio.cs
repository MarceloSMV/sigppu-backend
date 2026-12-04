using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface IEstudianteRepositorio
{
    Task<Estudiante?> BuscarPorCorreoAsync(string correo, CancellationToken cancelacion = default);

    Task<Estudiante?> BuscarPorCodigoAsync(string codigoEstudiante, CancellationToken cancelacion = default);

    Task<Estudiante?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default);

    Task AgregarAsync(Estudiante estudiante, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
