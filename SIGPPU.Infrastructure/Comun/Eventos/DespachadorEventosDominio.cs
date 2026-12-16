using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SIGPPU.Application.Comun.Eventos;
using SIGPPU.Domain.Comun;

namespace SIGPPU.Infrastructure.Comun.Eventos;

// Implementacion del Observer: entrega cada evento a los observadores registrados para su tipo y para cada uno de sus
// tipos base (p. ej. ExpedienteAsignadoEvento -> EventoTransicionExpediente -> EventoExpediente -> EventoDominio).
public class DespachadorEventosDominio(IServiceProvider servicios, ILogger<DespachadorEventosDominio> logger) : IDespachadorEventosDominio
{
    public async Task DespacharAntesDeConfirmarAsync(IReadOnlyList<EventoDominio> eventos, CancellationToken cancelacion)
    {
        foreach (var evento in eventos)
        {
            foreach (var (observador, metodo) in Observadores(typeof(IObservadorAntesDeConfirmar<>), evento))
            {
                await (Task)metodo.Invoke(observador, [evento, cancelacion])!;
            }
        }
    }

    public async Task DespacharDespuesDeConfirmarAsync(IReadOnlyList<EventoDominio> eventos, CancellationToken cancelacion)
    {
        foreach (var evento in eventos)
        {
            foreach (var (observador, metodo) in Observadores(typeof(IObservadorDespuesDeConfirmar<>), evento))
            {
                try
                {
                    await (Task)metodo.Invoke(observador, [evento, cancelacion])!;
                }
                catch (Exception excepcion)
                {
                    logger.LogWarning(
                        "Observador {Observador} fallo con el evento {Evento}: {Error}",
                        observador.GetType().Name, evento.GetType().Name, (excepcion.InnerException ?? excepcion).GetType().Name);
                }
            }
        }
    }

    private IEnumerable<(object Observador, MethodInfo Metodo)> Observadores(Type interfazAbierta, EventoDominio evento)
    {
        for (var tipo = evento.GetType(); tipo is not null && typeof(EventoDominio).IsAssignableFrom(tipo); tipo = tipo.BaseType)
        {
            var interfaz = interfazAbierta.MakeGenericType(tipo);
            var metodo = interfaz.GetMethod("AlOcurrirAsync")!;
            foreach (var observador in servicios.GetServices(interfaz))
            {
                if (observador is not null)
                {
                    yield return (observador, metodo);
                }
            }
        }
    }
}
