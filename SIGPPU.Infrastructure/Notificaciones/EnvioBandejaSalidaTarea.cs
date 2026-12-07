using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SIGPPU.Application.Notificaciones;

namespace SIGPPU.Infrastructure.Notificaciones;

// Proceso en segundo plano de la bandeja de salida (patron Outbox): cada pocos segundos envia los correos pendientes.
// Intervalo configurable en Correo:IntervaloBandejaSegundos (por defecto 10 s). Pensado para una sola instancia de la API.
public class EnvioBandejaSalidaTarea(IServiceScopeFactory scopes, IConfiguration configuration, ILogger<EnvioBandejaSalidaTarea> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken detencion)
    {
        var segundos = configuration.GetValue("Correo:IntervaloBandejaSegundos", 10);
        using var temporizador = new PeriodicTimer(TimeSpan.FromSeconds(Math.Max(1, segundos)));

        do
        {
            try
            {
                using var alcance = scopes.CreateScope();
                var resultado = await alcance.ServiceProvider.GetRequiredService<EnviarMensajesPendientesCasoUso>()
                    .EjecutarAsync(detencion);
                if (resultado.Enviados + resultado.Fallidos > 0)
                {
                    // RN-16: solo cantidades, sin destinatarios ni contenido.
                    logger.LogInformation(
                        "Bandeja de salida: {Enviados} enviado(s), {Fallidos} con falla (se reintentarán)",
                        resultado.Enviados, resultado.Fallidos);
                }
            }
            catch (Exception excepcion) when (excepcion is not OperationCanceledException)
            {
                // La base puede no estar lista (p. ej. al arrancar); se reintenta en el siguiente ciclo.
                logger.LogWarning("Bandeja de salida: ciclo omitido ({Error})", excepcion.GetType().Name);
            }
        }
        while (await temporizador.WaitForNextTickAsync(detencion));
    }
}
