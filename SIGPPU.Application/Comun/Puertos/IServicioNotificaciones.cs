using SIGPPU.Application.Comun.Correo;

namespace SIGPPU.Application.Comun.Puertos;

// El adaptador decide como se ve el correo (cambio #48): recibe el contenido estructurado, no HTML.
public interface IServicioNotificaciones
{
    Task EnviarAsync(string destinatario, MensajeCorreo mensaje, CancellationToken cancelacion = default);
}
