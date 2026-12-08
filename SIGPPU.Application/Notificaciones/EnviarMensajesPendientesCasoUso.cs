using SIGPPU.Application.Comun.Correo;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Notificaciones.Puertos;

namespace SIGPPU.Application.Notificaciones;

public record ResultadoEnvioBandejaDto(int Enviados, int Fallidos);

// Vacia la bandeja de salida (lo invoca una tarea en segundo plano). Cada mensaje se guarda por separado: un correo
// que falla no impide los demas ni deshace los ya enviados.
public class EnviarMensajesPendientesCasoUso(
    IMensajeSalidaRepositorio mensajes, IServicioNotificaciones correo, IRelojSistema reloj)
{
    public const int LoteMaximo = 20;

    public async Task<ResultadoEnvioBandejaDto> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var enviados = 0;
        var fallidos = 0;
        foreach (var mensaje in await mensajes.ListarListosParaEnviarAsync(reloj.UtcAhora, LoteMaximo, cancelacion))
        {
            try
            {
                await correo.EnviarAsync(
                    mensaje.Destinatario, MensajeCorreo.Deserializar(mensaje.Asunto, mensaje.Cuerpo), cancelacion);
                mensaje.RegistrarEnvio(reloj.UtcAhora);
                enviados++;
            }
            catch (Exception excepcion) when (excepcion is not OperationCanceledException)
            {
                mensaje.RegistrarFallo(excepcion.GetType().Name, reloj.UtcAhora);
                fallidos++;
            }

            await mensajes.GuardarCambiosAsync(cancelacion);
        }

        return new ResultadoEnvioBandejaDto(enviados, fallidos);
    }
}
