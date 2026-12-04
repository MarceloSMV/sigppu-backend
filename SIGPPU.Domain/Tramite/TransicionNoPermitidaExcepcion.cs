namespace SIGPPU.Domain.Tramite;

public class TransicionNoPermitidaExcepcion(EstadoExpediente desde, EstadoExpediente hacia)
    : Exception($"No se puede transicionar de {desde} a {hacia}.")
{
    public EstadoExpediente Desde { get; } = desde;

    public EstadoExpediente Hacia { get; } = hacia;
}
