namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoRecibido : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Recibido;

    public override IReadOnlyList<EstadoExpediente> Aceptar() => [EstadoExpediente.Derivado];
}
