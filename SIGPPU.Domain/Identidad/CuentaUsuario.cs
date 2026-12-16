using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

// Template Method: Practicante, Docente y Secretaria comparten el algoritmo de acceso y de cambio de
// contrasena; cada cuenta define solo sus pasos propios (cuando puede iniciar sesion, donde guarda su contrasena y,
// el practicante, el aviso de cuenta bloqueada). No es una entidad aparte: cada cuenta sigue en su propia tabla.
public abstract class CuentaUsuario : RaizAgregado<UsuarioId>
{
    public Correo Correo { get; protected set; } = null!;

    public abstract string CodigoAcceso { get; }

    public abstract bool PuedeIniciarSesion { get; }

    protected abstract string? HashContrasenaVigente { get; }

    // Plantilla: primero el gancho de estado (puede rechazar con un motivo), luego la cuenta debe poder iniciar sesion
    // y la contrasena debe coincidir. Devuelve false ante credenciales invalidas, sin revelar cual fallo.
    public bool Autenticar(string contrasena, Func<string, string, bool> verificarHash)
    {
        ValidarEstadoParaAcceso();
        return PuedeIniciarSesion && HashContrasenaVigente is { } hash && verificarHash(hash, contrasena);
    }

    public void CambiarContrasena(string nuevoHash)
    {
        if (string.IsNullOrWhiteSpace(nuevoHash))
        {
            throw new ExcepcionDominio("La contrasena es obligatoria.");
        }

        AsignarHashContrasena(nuevoHash);
    }

    // Gancho: por defecto no hay nada que advertir.
    protected virtual void ValidarEstadoParaAcceso()
    {
    }

    protected abstract void AsignarHashContrasena(string hash);
}
