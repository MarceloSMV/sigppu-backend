namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoPresentado : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.Presentado;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas =>
        [EstadoExpediente.Recibido, EstadoExpediente.Borrador];
}
