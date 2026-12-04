namespace SIGPPU.Domain.Comun;

public abstract class RaizAgregado<TId> : EntidadBase<TId> where TId : notnull
{
    private readonly List<EventoDominio> _eventos = [];

    public IReadOnlyList<EventoDominio> EventosDominio => _eventos;

    protected void RegistrarEvento(EventoDominio evento) => _eventos.Add(evento);

    public void LimpiarEventos() => _eventos.Clear();
}
