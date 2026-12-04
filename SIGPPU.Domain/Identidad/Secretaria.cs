using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public sealed class Secretaria : RaizAgregado<UsuarioId>
{
    public string CodigoSecretaria { get; private set; } = string.Empty;
    public Correo Correo { get; private set; } = null!;
    public string HashContrasena { get; private set; } = string.Empty;
    public string Nombres { get; private set; } = string.Empty;
    public bool Activo { get; private set; } = true;

    private Secretaria()
    {
    }

    public static Secretaria Registrar(string codigoSecretaria, string hashContrasena, string nombres)
    {
        if (string.IsNullOrWhiteSpace(codigoSecretaria))
        {
            throw new ExcepcionDominio("El codigo de secretaria es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(hashContrasena))
        {
            throw new ExcepcionDominio("La contrasena es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(nombres))
        {
            throw new ExcepcionDominio("El nombre es obligatorio.");
        }

        return new Secretaria
        {
            Id = UsuarioId.Nuevo(),
            CodigoSecretaria = codigoSecretaria,
            Correo = new Correo($"{codigoSecretaria}@untels.edu.pe"),
            HashContrasena = hashContrasena,
            Nombres = nombres,
            Activo = true,
        };
    }

    public void CambiarContrasena(string nuevoHash)
    {
        if (string.IsNullOrWhiteSpace(nuevoHash))
        {
            throw new ExcepcionDominio("La contrasena es obligatoria.");
        }

        HashContrasena = nuevoHash;
    }
}
