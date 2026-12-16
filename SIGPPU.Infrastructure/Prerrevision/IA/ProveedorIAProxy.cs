using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Prerrevision.Puertos;

namespace SIGPPU.Infrastructure.Prerrevision.IA;

public class ProveedorIAProxy(IServiceProvider servicios, IOptions<IAOpciones> opciones, ILogger<ProveedorIAProxy> log) : IProveedorIA
{
    private IProveedorIA? _real;

    public string Nombre => Real.Nombre;

    private IProveedorIA Real => _real ??= ResolverProveedor();

    public async Task<string> GenerarJsonAsync(string instrucciones, string contenido, CancellationToken cancelacion = default)
    {
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancelacion);
        limite.CancelAfter(TimeSpan.FromSeconds(opciones.Value.TiempoLimiteSegundos));
        var cronometro = Stopwatch.StartNew();

        try
        {
            var respuesta = await Real.GenerarJsonAsync(instrucciones, contenido, limite.Token);
            log.LogInformation("IA {Proveedor} respondio en {Milisegundos} ms.", Real.Nombre, cronometro.ElapsedMilliseconds);
            return respuesta;
        }
        catch (Exception excepcion) when (!cancelacion.IsCancellationRequested)
        {
            log.LogWarning("IA {Proveedor} no disponible tras {Milisegundos} ms ({Tipo}).",
                Real.Nombre, cronometro.ElapsedMilliseconds, excepcion.GetType().Name);
            throw new ExcepcionServicioNoDisponible("El servicio de inteligencia artificial no esta disponible.");
        }
    }

    private IProveedorIA ResolverProveedor()
    {
        var nombre = opciones.Value.Proveedor;
        var proveedor = servicios.GetKeyedService<IProveedorIA>(nombre);
        if (proveedor is not null)
        {
            return proveedor;
        }

        log.LogWarning("Proveedor de IA '{Proveedor}' no registrado; se usa el simulado.", nombre);
        return servicios.GetRequiredKeyedService<IProveedorIA>(ProveedorIASimulado.NombreProveedor);
    }
}
