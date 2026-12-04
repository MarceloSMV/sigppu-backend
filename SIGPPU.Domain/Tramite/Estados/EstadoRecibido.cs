namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoRecibido : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.Recibido;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas => [EstadoExpediente.Derivado];
}
