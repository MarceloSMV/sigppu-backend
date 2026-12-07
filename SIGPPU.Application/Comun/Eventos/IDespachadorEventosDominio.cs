using SIGPPU.Domain.Comun;

namespace SIGPPU.Application.Comun.Eventos;

// Puerto: entrega los eventos de dominio a sus observadores. Lo invoca la unidad de trabajo (persistencia) al guardar.
public interface IDespachadorEventosDominio
{
    Task DespacharAntesDeConfirmarAsync(IReadOnlyList<EventoDominio> eventos, CancellationToken cancelacion);

    Task DespacharDespuesDeConfirmarAsync(IReadOnlyList<EventoDominio> eventos, CancellationToken cancelacion);
}
