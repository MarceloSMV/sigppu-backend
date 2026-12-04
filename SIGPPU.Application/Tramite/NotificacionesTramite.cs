using SIGPPU.Application.Comun.Puertos;

namespace SIGPPU.Application.Tramite;

internal static class NotificacionesTramite
{
    public static async Task EnviarSinBloquear(
        IServicioNotificaciones notificaciones, string? destinatario, string asunto, string cuerpo, CancellationToken cancelacion)
    {
        if (string.IsNullOrWhiteSpace(destinatario))
        {
            return;
        }

        try
        {
            await notificaciones.EnviarAsync(destinatario, asunto, cuerpo, cancelacion);
        }
        catch (Exception)
        {
            // Una caida del proveedor de correo no revierte el tramite (seccion 5.3).
        }
    }
}
