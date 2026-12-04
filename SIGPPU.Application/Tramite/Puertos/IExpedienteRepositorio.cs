using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite.Puertos;

public interface IExpedienteRepositorio
{
    Task<Expediente?> BuscarPorIdAsync(ExpedienteId id, CancellationToken cancelacion = default);

    Task<Expediente?> BuscarActivoDelEstudianteAsync(UsuarioId estudianteId, CancellationToken cancelacion = default);

    Task<IReadOnlyList<Expediente>> ListarDelEstudianteAsync(UsuarioId estudianteId, CancellationToken cancelacion = default);

    Task<IReadOnlyList<Expediente>> ListarTodosAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<Expediente>> ListarPorEstadoAsync(EstadoExpediente estado, CancellationToken cancelacion = default);

    Task AgregarAsync(Expediente expediente, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
