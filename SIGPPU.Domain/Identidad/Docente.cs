using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public sealed class Docente : CuentaUsuario
{
    public string CodigoDocente { get; private set; } = string.Empty;
    public string HashContrasena { get; private set; } = string.Empty;
    public string Nombres { get; private set; } = string.Empty;
    public string ApellidoPaterno { get; private set; } = string.Empty;
    public string ApellidoMaterno { get; private set; } = string.Empty;
    public bool Activo { get; private set; } = true;

    public string NombreCompleto => $"{Nombres} {ApellidoPaterno} {ApellidoMaterno}".Trim();

    private Docente()
    {
    }

    public static Docente Registrar(
        string codigoDocente, string correo, string hashContrasena, string nombres, string apellidoPaterno, string apellidoMaterno)
    {
        if (string.IsNullOrWhiteSpace(codigoDocente))
        {
            throw new ExcepcionDominio("El codigo de docente es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(hashContrasena))
        {
            throw new ExcepcionDominio("La contrasena es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidoPaterno))
        {
            throw new ExcepcionDominio("El nombre y el apellido paterno son obligatorios.");
        }

        return new Docente
        {
            Id = UsuarioId.Nuevo(),
            CodigoDocente = codigoDocente,
            Correo = new Correo(correo),
            HashContrasena = hashContrasena,
            Nombres = nombres,
            ApellidoPaterno = apellidoPaterno,
            ApellidoMaterno = apellidoMaterno,
            Activo = true,
        };
    }

    public override string CodigoAcceso => CodigoDocente;

    public override bool PuedeIniciarSesion => Activo;

    protected override string? HashContrasenaVigente => HashContrasena;

    protected override void AsignarHashContrasena(string hash) => HashContrasena = hash;
}
