using SIGPPU.Domain.Comun;

namespace SIGPPU.Application.Comun.Eventos;

// Patron Observer: los agregados publican eventos de dominio y los observadores reaccionan, sin que el caso de uso
// sepa quienes son. Un observador puede suscribirse a un evento concreto o a una base comun (p. ej. a todas las
// transiciones del expediente); el despachador entrega cada evento a los observadores de su tipo y de sus tipos base.

public interface IObservadorAntesDeConfirmar<in TEvento> where TEvento : EventoDominio
{
    Task AlOcurrirAsync(TEvento evento, CancellationToken cancelacion);
}

public interface IObservadorDespuesDeConfirmar<in TEvento> where TEvento : EventoDominio
{
    Task AlOcurrirAsync(TEvento evento, CancellationToken cancelacion);
}
