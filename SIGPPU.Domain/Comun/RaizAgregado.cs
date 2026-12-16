namespace SIGPPU.Domain.Comun;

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
