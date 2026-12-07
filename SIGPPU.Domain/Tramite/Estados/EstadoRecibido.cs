namespace SIGPPU.Domain.Tramite.Estados;

// Recibido con el flujo anterior a "Aceptar" (recibir y derivar eran dos pasos): solo falta derivarlo a la comision (RF-14).
public sealed class EstadoRecibido : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Recibido;

    public override EstadoExpediente Derivar() => EstadoExpediente.Derivado;

    public override IReadOnlyList<EstadoExpediente> Aceptar() => [EstadoExpediente.Derivado];
}
