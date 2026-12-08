using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public sealed class Secretaria : CuentaUsuario
{
    public string CodigoSecretaria { get; private set; } = string.Empty;
    public string HashContrasena { get; private set; } = string.Empty;
    public string Nombres { get; private set; } = string.Empty;
    public bool Activo { get; private set; } = true;

    private Secretaria()
    {
    }

    public static Secretaria Registrar(string codigoSecretaria, string correo, string hashContrasena, string nombres)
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
            Correo = new Correo(correo),
            HashContrasena = hashContrasena,
            Nombres = nombres,
            Activo = true,
        };
    }

    public override string CodigoAcceso => CodigoSecretaria;

    public override bool PuedeIniciarSesion => Activo;

    protected override string? HashContrasenaVigente => HashContrasena;

    protected override void AsignarHashContrasena(string hash) => HashContrasena = hash;
}
