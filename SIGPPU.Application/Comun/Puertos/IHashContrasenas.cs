namespace SIGPPU.Application.Comun.Puertos;

public interface IHashContrasenas
{
    string Hash(string contrasena);

    bool Verificar(string hash, string contrasena);
}
