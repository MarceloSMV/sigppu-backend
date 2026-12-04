using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public readonly record struct TokenRecuperacionId(Guid Valor)
{
    public static TokenRecuperacionId Nuevo() => new(Guid.NewGuid());
}

public class TokenRecuperacion : EntidadBase<TokenRecuperacionId>
{
    public UsuarioId UsuarioId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime Expira { get; private set; }
    public bool Usado { get; private set; }

    private TokenRecuperacion()
    {
    }

    public static TokenRecuperacion Generar(UsuarioId usuarioId, string tokenHash, DateTime expira)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new ExcepcionDominio("El token es obligatorio.");
        }

        return new TokenRecuperacion
        {
            Id = TokenRecuperacionId.Nuevo(),
            UsuarioId = usuarioId,
            TokenHash = tokenHash,
            Expira = expira,
            Usado = false,
        };
    }

    public void MarcarUsado(DateTime ahora)
    {
        if (Usado)
        {
            throw new ExcepcionDominio("El token ya fue usado.");
        }

        if (ahora > Expira)
        {
            throw new ExcepcionDominio("El token esta vencido.");
        }

        Usado = true;
    }
}
