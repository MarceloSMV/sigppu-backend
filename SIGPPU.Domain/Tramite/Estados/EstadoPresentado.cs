namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoPresentado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Presentado;

    public override EstadoExpediente DevolverPorIncompleto() => EstadoExpediente.Borrador;

    public override EstadoExpediente Recibir() => EstadoExpediente.Recibido;

    public override IReadOnlyList<EstadoExpediente> Aceptar() => [EstadoExpediente.Recibido, EstadoExpediente.Derivado];
}
