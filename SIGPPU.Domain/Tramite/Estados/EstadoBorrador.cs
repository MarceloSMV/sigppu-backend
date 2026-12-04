namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoBorrador : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.Borrador;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas => [EstadoExpediente.Presentado];
}
