using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad.Contratos;

public record UsuarioResumenDto(UsuarioId Id, string Correo, string Nombres, string? Codigo = null);

public interface IConsultaUsuarios
{
    Task<UsuarioResumenDto?> ObtenerAsync(UsuarioId id, CancellationToken cancelacion = default);

    // Correos de las cuentas activas de la Secretaria de la Escuela (avisos del tramite que le tocan, cambio #39).
    Task<IReadOnlyList<string>> CorreosSecretariaAsync(CancellationToken cancelacion = default);
}
