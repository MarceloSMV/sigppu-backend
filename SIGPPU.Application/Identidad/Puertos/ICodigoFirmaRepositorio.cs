using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface ICodigoFirmaRepositorio
{
    // Codigos aun no usados ni anulados de ese usuario para esa referencia (el mas reciente primero).
    Task<IReadOnlyList<CodigoFirma>> ListarPendientesAsync(Guid referencia, UsuarioId usuarioId, CancellationToken cancelacion = default);

    void Agregar(CodigoFirma codigo);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
