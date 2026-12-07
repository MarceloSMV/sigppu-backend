namespace SIGPPU.Domain.Comun;

// Contrato no generico para que la unidad de trabajo recoja los eventos de cualquier agregado.
public interface IPublicaEventosDominio
{
    IReadOnlyList<EventoDominio> EventosDominio { get; }

    void LimpiarEventos();
}

public abstract class RaizAgregado<TId> : EntidadBase<TId>, IPublicaEventosDominio where TId : notnull
{
    private readonly List<EventoDominio> _eventos = [];

    public IReadOnlyList<EventoDominio> EventosDominio => _eventos;

    protected void RegistrarEvento(EventoDominio evento) => _eventos.Add(evento);

    public void LimpiarEventos() => _eventos.Clear();
}
