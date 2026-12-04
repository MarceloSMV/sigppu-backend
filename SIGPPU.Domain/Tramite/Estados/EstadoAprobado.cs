namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoAprobado : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.Aprobado;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas => [EstadoExpediente.Concluido];
}
