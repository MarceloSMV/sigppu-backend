namespace SIGPPU.Domain.Tramite.Estados;

public interface IEstadoExpediente
{
    EstadoExpediente Nombre { get; }

    IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas { get; }

    void ExigirTransicionValida(EstadoExpediente destino)
    {
        if (!TransicionesPermitidas.Contains(destino))
        {
            throw new TransicionNoPermitidaExcepcion(Nombre, destino);
        }
    }
}
