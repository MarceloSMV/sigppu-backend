namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoDerivado : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.Derivado;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas => [EstadoExpediente.Asignado];
}
