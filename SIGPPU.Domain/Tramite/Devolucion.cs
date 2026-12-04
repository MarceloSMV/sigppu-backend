using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public readonly record struct DevolucionId(Guid Valor)
{
    public static DevolucionId Nuevo() => new(Guid.NewGuid());
}

public sealed class Devolucion : EntidadBase<DevolucionId>
{
    public DateTime FechaNotificacion { get; private set; }
    public DateTime FechaLimite { get; private set; }
    public UsuarioId NotificadaPorId { get; private set; }
    public bool AlertaVencimientoEnviada { get; private set; }

    private Devolucion()
    {
    }

    public static Devolucion Crear(DateTime fechaNotificacion, DateTime fechaLimite, UsuarioId notificadaPorId) => new()
    {
        Id = DevolucionId.Nuevo(),
        FechaNotificacion = fechaNotificacion,
        FechaLimite = fechaLimite,
        NotificadaPorId = notificadaPorId,
        AlertaVencimientoEnviada = false,
    };

    public void MarcarAlertaVencimientoEnviada() => AlertaVencimientoEnviada = true;
}
