using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Domain.Prerrevision;

public readonly record struct ClasificacionInformeId(Guid Valor)
{
    public static ClasificacionInformeId Nuevo() => new(Guid.NewGuid());
}

public enum OrigenClasificacion
{
    IA,
    Presidente,
}

public sealed class ClasificacionInforme : RaizAgregado<ClasificacionInformeId>
{
    // Codigo de reserva del catalogo de Configuracion; se repite aqui para no depender de otro contexto.
    public const string CodigoOtro = "OTRO";

    public VersionInformeId VersionInformeId { get; private set; }
    public string AreaPrincipal { get; private set; } = string.Empty;
    public string? AreaSecundaria { get; private set; }
    public string? Justificacion { get; private set; }
    public OrigenClasificacion Origen { get; private set; }
    public string AreaPrincipalIA { get; private set; } = string.Empty;
    public string? AreaSecundariaIA { get; private set; }
    public DateTime Fecha { get; private set; }

    public string? AreaSugeridaNombre { get; private set; }
    public string? AreaSugeridaDescripcion { get; private set; }

    private ClasificacionInforme()
    {
    }

    public static ClasificacionInforme DeIA(
        VersionInformeId versionId, string areaPrincipal, string? areaSecundaria, string? justificacion, DateTime fechaUtc,
        string? areaSugeridaNombre = null, string? areaSugeridaDescripcion = null)
    {
        var conSugerencia = areaPrincipal == CodigoOtro && !string.IsNullOrWhiteSpace(areaSugeridaNombre);
        var secundaria = areaSecundaria == areaPrincipal ? null : areaSecundaria;
        return new ClasificacionInforme
        {
            Id = ClasificacionInformeId.Nuevo(),
            VersionInformeId = versionId,
            AreaPrincipal = areaPrincipal,
            AreaSecundaria = secundaria,
            Justificacion = justificacion,
            Origen = OrigenClasificacion.IA,
            AreaPrincipalIA = areaPrincipal,
            AreaSecundariaIA = secundaria,
            Fecha = fechaUtc,
            AreaSugeridaNombre = conSugerencia ? areaSugeridaNombre!.Trim() : null,
            AreaSugeridaDescripcion = conSugerencia ? areaSugeridaDescripcion?.Trim() : null,
        };
    }

    public void Corregir(string areaPrincipal, string? areaSecundaria, DateTime fechaUtc)
    {
        if (string.IsNullOrWhiteSpace(areaPrincipal))
        {
            throw new ExcepcionDominio("El area principal es obligatoria.");
        }

        AreaPrincipal = areaPrincipal;
        AreaSecundaria = areaSecundaria == areaPrincipal ? null : areaSecundaria;
        Origen = OrigenClasificacion.Presidente;
        Fecha = fechaUtc;
    }
}
