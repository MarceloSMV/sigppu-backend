using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public class RegistroTrazabilidad : EntidadBase<RegistroTrazabilidadId>
{
    public ExpedienteId ExpedienteId { get; private set; }
    public UsuarioId UsuarioId { get; private set; }
    public string Accion { get; private set; } = string.Empty;
    public string? EstadoAnterior { get; private set; }
    public string EstadoNuevo { get; private set; } = string.Empty;
    public DateTime FechaHora { get; private set; }
    public string? Detalle { get; private set; }

    private RegistroTrazabilidad()
    {
    }

    public static RegistroTrazabilidad Crear(
        ExpedienteId expedienteId,
        UsuarioId usuarioId,
        string accion,
        string? estadoAnterior,
        string estadoNuevo,
        DateTime fechaHora,
        string? detalle) =>
        new()
        {
            Id = RegistroTrazabilidadId.Nuevo(),
            ExpedienteId = expedienteId,
            UsuarioId = usuarioId,
            Accion = accion,
            EstadoAnterior = estadoAnterior,
            EstadoNuevo = estadoNuevo,
            FechaHora = fechaHora,
            Detalle = detalle,
        };
}
