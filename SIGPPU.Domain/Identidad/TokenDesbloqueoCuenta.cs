using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public readonly record struct TokenDesbloqueoCuentaId(Guid Valor)
{
    public static TokenDesbloqueoCuentaId Nuevo() => new(Guid.NewGuid());
}

public sealed class TokenDesbloqueoCuenta : EntidadBase<TokenDesbloqueoCuentaId>
{
    public UsuarioId EstudianteId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public bool Usado { get; private set; }

    private TokenDesbloqueoCuenta()
    {
    }

    public static TokenDesbloqueoCuenta Generar(UsuarioId estudianteId, string tokenHash) => new()
    {
        Id = TokenDesbloqueoCuentaId.Nuevo(),
        EstudianteId = estudianteId,
        TokenHash = tokenHash,
        Usado = false,
    };

    public void MarcarUsado()
    {
        if (Usado)
        {
            throw new ExcepcionDominio("El token ya fue usado.");
        }

        Usado = true;
    }
}
