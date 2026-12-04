namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoObservado : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.Observado;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas => [EstadoExpediente.Asignado];
}
