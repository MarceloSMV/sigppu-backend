using SIGPPU.Application.Comun.Puertos;

namespace SIGPPU.Infrastructure.Comun.Notificaciones;

public class CorreoArchivoNotificador(string carpetaDestino) : IServicioNotificaciones
{
    public async Task EnviarAsync(string destinatario, string asunto, string cuerpo, CancellationToken cancelacion = default)
    {
        Directory.CreateDirectory(carpetaDestino);

        var ruta = Path.Combine(carpetaDestino, $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}.eml");
        var contenido = $"To: {destinatario}\r\nSubject: {asunto}\r\nDate: {DateTime.UtcNow:R}\r\n\r\n{cuerpo}\r\n";

        await File.WriteAllTextAsync(ruta, contenido, cancelacion);
    }
}
