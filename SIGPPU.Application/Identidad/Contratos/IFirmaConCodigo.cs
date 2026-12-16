using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Contratos;

public record CodigoFirmaEnviadoDto(string Correo, int VigenciaMinutos);

public interface IFirmaConCodigo
{
    Task<CodigoFirmaEnviadoDto> EnviarCodigoAsync(UsuarioId usuarioId, Guid referencia, string proposito, CancellationToken cancelacion = default);

    Task ExigirCodigoAsync(UsuarioId usuarioId, Guid referencia, string? codigo, CancellationToken cancelacion = default);
}
