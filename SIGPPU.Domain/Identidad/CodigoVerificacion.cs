using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Identidad;

public readonly record struct CodigoVerificacionId(Guid Valor)
{
    public static CodigoVerificacionId Nuevo() => new(Guid.NewGuid());
}

public enum ResultadoVerificacionCodigo
{
    Correcto,
    Incorrecto,
    CodigoAgotado,
    CodigoVencido,
}

public sealed class CodigoVerificacion : EntidadBase<CodigoVerificacionId>
{
    private const int IntentosMaximos = 3;

    public string CodigoHash { get; private set; } = string.Empty;
    public DateTime Expira { get; private set; }
    public int IntentosFallidos { get; private set; }
    public int Generacion { get; private set; }
    public bool Vigente { get; private set; }
    public DateTime? VerificadoEn { get; private set; }

    private CodigoVerificacion()
    {
    }

    public static CodigoVerificacion Crear(string codigoHash, DateTime ahoraUtc, TimeSpan vigencia, int generacion) => new()
    {
        Id = CodigoVerificacionId.Nuevo(),
        CodigoHash = codigoHash,
        Expira = ahoraUtc.Add(vigencia),
        IntentosFallidos = 0,
        Generacion = generacion,
        Vigente = true,
    };

    public bool EstaVencidoPorTiempo(DateTime ahoraUtc) => ahoraUtc > Expira;

    public void RegistrarFallo()
    {
        IntentosFallidos++;
        if (IntentosFallidos >= IntentosMaximos)
        {
            Vigente = false;
        }
    }

    public void Agotar() => Vigente = false;

    public void MarcarVerificado(DateTime ahoraUtc) => VerificadoEn = ahoraUtc;

    public bool PermiteCompletarRegistro(DateTime ahoraUtc, TimeSpan plazo) =>
        Vigente && VerificadoEn is { } verificado && ahoraUtc <= verificado.Add(plazo);
}
