namespace SIGPPU.Application.Comun.Puertos;

public interface IServicioNotificaciones
{
    Task EnviarAsync(string destinatario, string asunto, string cuerpo, CancellationToken cancelacion = default);
}
