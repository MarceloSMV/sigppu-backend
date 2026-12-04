using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Comun.Puertos;

public interface IUsuarioActual
{
    UsuarioId Id { get; }

    Rol Rol { get; }
}
