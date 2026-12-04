using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Comun.Puertos;

public interface IGeneradorTokenAcceso
{
    string Generar(UsuarioId id, Rol rol, string nombres, out DateTime expiraUtc);
}
