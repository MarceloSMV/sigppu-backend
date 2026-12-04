namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoAsignado : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.Asignado;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas => [EstadoExpediente.EnVerificacionPresidente];
}
