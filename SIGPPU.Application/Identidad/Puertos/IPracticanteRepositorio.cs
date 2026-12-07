using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface IPracticanteRepositorio
{
    Task<Practicante?> BuscarPorCodigoAsync(string codigoEstudiante, CancellationToken cancelacion = default);

    Task<Practicante?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default);

    Task AgregarAsync(Practicante practicante, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
