using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Prerrevision;

public enum OrigenIncumplimiento
{
    Regla,
    IA,
}

public enum Severidad
{
    Error,
    Advertencia,
    Sugerencia,
}

public sealed class Incumplimiento : EntidadBase<IncumplimientoId>
{
    public ReglaPrerrevisionId? ReglaId { get; private set; }
    public OrigenIncumplimiento Origen { get; private set; }
    public string Ubicacion { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public Severidad Severidad { get; private set; }

    private Incumplimiento()
    {
    }

    public static Incumplimiento DeRegla(ReglaPrerrevisionId reglaId, string ubicacion, string descripcion, Severidad severidad) => new()
    {
        Id = IncumplimientoId.Nuevo(),
        ReglaId = reglaId,
        Origen = OrigenIncumplimiento.Regla,
        Ubicacion = ubicacion,
        Descripcion = descripcion,
        Severidad = severidad,
    };

    public static Incumplimiento DeIA(string ubicacion, string descripcion, Severidad severidad) => new()
    {
        Id = IncumplimientoId.Nuevo(),
        ReglaId = null,
        Origen = OrigenIncumplimiento.IA,
        Ubicacion = ubicacion,
        Descripcion = descripcion,
        Severidad = severidad,
    };
}
