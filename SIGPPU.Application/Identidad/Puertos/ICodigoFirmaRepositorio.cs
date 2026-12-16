using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Puertos;

public interface ICodigoFirmaRepositorio
{
    Task<IReadOnlyList<CodigoFirma>> ListarPendientesAsync(Guid referencia, UsuarioId usuarioId, CancellationToken cancelacion = default);

    void Agregar(CodigoFirma codigo);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
