using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Domain.Prerrevision;

public enum ModalidadPrerrevision
{
    Automatica,
    Manual,
}

public sealed class Prerrevision : RaizAgregado<PrerrevisionId>
{
    private readonly List<Incumplimiento> _incumplimientos = [];

    public VersionInformeId VersionInformeId { get; private set; }
    public ModalidadPrerrevision Modalidad { get; private set; }
    public string? MotivoManual { get; private set; }
    public DateTime FechaInicio { get; private set; }
    public long DuracionMs { get; private set; }
    public IReadOnlyList<Incumplimiento> Incumplimientos => _incumplimientos;

    private Prerrevision()
    {
    }

    public static Prerrevision Crear(
        VersionInformeId versionId,
        ModalidadPrerrevision modalidad,
        string? motivoManual,
        IEnumerable<Incumplimiento> incumplimientos,
        DateTime fechaInicio,
        long duracionMs)
    {
        var prerrevision = new Prerrevision
        {
            Id = PrerrevisionId.Nuevo(),
            VersionInformeId = versionId,
            Modalidad = modalidad,
            MotivoManual = motivoManual,
            FechaInicio = fechaInicio,
            DuracionMs = duracionMs,
        };

        prerrevision._incumplimientos.AddRange(incumplimientos);
        return prerrevision;
    }
}
