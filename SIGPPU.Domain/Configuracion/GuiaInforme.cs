using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Configuracion;

public class GuiaInforme : RaizAgregado<GuiaInformeId>
{
    private readonly List<PuntoEstructura> _puntos = [];
    private readonly List<ReglaPrerrevision> _reglas = [];

    public string Version { get; private set; } = string.Empty;
    public bool Vigente { get; private set; }
    public IReadOnlyList<PuntoEstructura> Puntos => _puntos;
    public IReadOnlyList<ReglaPrerrevision> Reglas => _reglas;

    private GuiaInforme()
    {
    }

    public static GuiaInforme Registrar(string version, IEnumerable<PuntoEstructura> puntos, IEnumerable<ReglaPrerrevision> reglas)
    {
        if (string.IsNullOrWhiteSpace(version))
        {
            throw new ExcepcionDominio("La version de la guia es obligatoria.");
        }

        var listaPuntos = puntos.ToList();
        if (listaPuntos.Count == 0)
        {
            throw new ExcepcionDominio("La guia debe tener al menos un punto de estructura.");
        }

        var guia = new GuiaInforme
        {
            Id = GuiaInformeId.Nuevo(),
            Version = version,
            Vigente = true,
        };

        guia._puntos.AddRange(listaPuntos);
        guia._reglas.AddRange(reglas);

        return guia;
    }

    public void MarcarNoVigente() => Vigente = false;
}
