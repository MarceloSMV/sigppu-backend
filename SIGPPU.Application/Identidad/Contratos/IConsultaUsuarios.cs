using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Contratos;

public record UsuarioResumenDto(UsuarioId Id, string Correo, string Nombres);

public interface IConsultaUsuarios
{
    Task<UsuarioResumenDto?> ObtenerAsync(UsuarioId id, CancellationToken cancelacion = default);
}
