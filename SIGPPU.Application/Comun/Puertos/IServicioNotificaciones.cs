using SIGPPU.Application.Comun.Correo;

namespace SIGPPU.Application.Comun.Puertos;

public interface IServicioNotificaciones
{
    Task EnviarAsync(string destinatario, MensajeCorreo mensaje, CancellationToken cancelacion = default);
}
