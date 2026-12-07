using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SIGPPU.Application.Tramite;

namespace SIGPPU.Infrastructure.Tramite;

public class AlertaPlazosVencidosTarea(IServiceScopeFactory scopes, IConfiguration configuration) : BackgroundService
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
        var correoSecretaria = configuration["Correo:CorreoSecretaria"] ?? configuration["Correo:Usuario"];
        await casoUso.EjecutarAsync(correoSecretaria, cancelacion);
    }
}
