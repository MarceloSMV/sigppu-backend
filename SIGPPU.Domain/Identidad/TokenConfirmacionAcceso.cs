using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public readonly record struct TokenConfirmacionAccesoId(Guid Valor)
{
    public static TokenConfirmacionAccesoId Nuevo() => new(Guid.NewGuid());
}

public sealed class TokenConfirmacionAcceso : EntidadBase<TokenConfirmacionAccesoId>
{
    public UsuarioId EstudianteId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public bool Usado { get; private set; }

    private TokenConfirmacionAcceso()
    {
    }

    public static TokenConfirmacionAcceso Generar(UsuarioId estudianteId, string tokenHash) => new()
    {
        Id = TokenConfirmacionAccesoId.Nuevo(),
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
