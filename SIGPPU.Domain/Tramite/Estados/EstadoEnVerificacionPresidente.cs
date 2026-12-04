namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoEnVerificacionPresidente : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.EnVerificacionPresidente;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas =>
        [EstadoExpediente.Asignado, EstadoExpediente.Observado, EstadoExpediente.Aprobado];
}
