using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite;
using SIGPPU.Infrastructure.Comun.Notificaciones;

namespace SIGPPU.Infrastructure.Tramite;

public class AlertaPlazosVencidosTarea(IServiceScopeFactory scopes, IOptions<SmtpOpciones> correoOpciones) : BackgroundService
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken detencion)
    {
        using var temporizador = new PeriodicTimer(Intervalo);

        do
        {
            await EjecutarUnaVezAsync(detencion);
        }
        while (await temporizador.WaitForNextTickAsync(detencion));
    }

    private async Task EjecutarUnaVezAsync(CancellationToken cancelacion)
    {
        using var alcance = scopes.CreateScope();
        var casoUso = alcance.ServiceProvider.GetRequiredService<AlertarPlazosVencidosCasoUso>();
        var notificaciones = alcance.ServiceProvider.GetRequiredService<IServicioNotificaciones>();

        var vencidos = await casoUso.EjecutarAsync(cancelacion);
        var correoSecretaria = correoOpciones.Value.CorreoSecretaria;
        if (vencidos.Count == 0 || string.IsNullOrWhiteSpace(correoSecretaria))
        {
            return;
        }

        var resumen = string.Join('\n', vencidos.Select(v => $"- {v.EmpresaNombre}"));
        try
        {
            await notificaciones.EnviarAsync(
                correoSecretaria, "SIGPPU: expedientes con plazo de subsanacion vencido",
                $"Los siguientes expedientes tienen el plazo referencial vencido:\n{resumen}", cancelacion);
        }
        catch (Exception)
        {
            // Una caida del proveedor de correo no debe detener la tarea periodica.
        }
    }
}
