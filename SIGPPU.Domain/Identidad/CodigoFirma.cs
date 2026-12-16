using SIGPPU.Domain.Comun;
namespace SIGPPU.Domain.Identidad;

public readonly record struct CodigoFirmaId(Guid Valor)
{
    public static CodigoFirmaId Nuevo() => new(Guid.NewGuid());
}

public sealed class CodigoFirma : RaizAgregado<CodigoFirmaId>
{
    public const int IntentosMaximos = 3;
    public static readonly TimeSpan Vigencia = TimeSpan.FromMinutes(10);

    public Guid Referencia { get; private set; }
    public UsuarioId UsuarioId { get; private set; }
    public string CodigoHash { get; private set; } = string.Empty;
    public DateTime Expira { get; private set; }
    public int IntentosFallidos { get; private set; }
    public DateTime? FechaUso { get; private set; }
    public bool Anulado { get; private set; }

    private CodigoFirma()
    {
    }

    public static CodigoFirma Crear(Guid referencia, UsuarioId usuarioId, string codigoHash, DateTime ahoraUtc) => new()
    {
        Id = CodigoFirmaId.Nuevo(),
        Referencia = referencia,
        UsuarioId = usuarioId,
        CodigoHash = codigoHash,
        Expira = ahoraUtc.Add(Vigencia),
    };

    public bool Disponible(DateTime ahoraUtc) =>
        !Anulado && FechaUso is null && IntentosFallidos < IntentosMaximos && ahoraUtc <= Expira;

    public void Anular() => Anulado = true;

    // Devuelve si el codigo es correcto; el que falla suma un intento (el caso de uso guarda antes de rechazar).
    public bool Verificar(string codigo, Func<string, string, bool> coincide, DateTime ahoraUtc)
    {
        if (!Disponible(ahoraUtc))
        {
            throw new ExcepcionDominio("El código de firma venció o se agotaron sus intentos. Solicita uno nuevo.");
        }

        if (!coincide(CodigoHash, codigo.Trim()))
        {
            IntentosFallidos++;
            return false;
        }

        FechaUso = ahoraUtc;
        return true;
    }
}
