using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public sealed class Asignacion : EntidadBase<AsignacionId>
{
    public UsuarioId DocenteId { get; private set; }
    public UsuarioId AsignadoPorId { get; private set; }
    public DateTime Fecha { get; private set; }
    public bool Activa { get; private set; }
    public bool FuePropuesta { get; private set; }
    public string? Motivo { get; private set; }

    private Asignacion()
    {
    }

    public static Asignacion Crear(UsuarioId docenteId, UsuarioId asignadoPorId, DateTime fecha, bool fuePropuesta, string? motivo)
    {
        return new Asignacion
        {
            Id = AsignacionId.Nuevo(),
            DocenteId = docenteId,
            AsignadoPorId = asignadoPorId,
            Fecha = fecha,
            Activa = true,
            FuePropuesta = fuePropuesta,
            Motivo = motivo,
        };
    }

    public void Desactivar() => Activa = false;
}
