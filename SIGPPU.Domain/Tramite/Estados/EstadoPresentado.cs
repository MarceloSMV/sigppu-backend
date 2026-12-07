namespace SIGPPU.Domain.Tramite.Estados;

// Secretaria revisa la completitud: devuelve al estudiante o acepta (recibe y deriva en un paso) (RF-13, RF-14).
public sealed class EstadoPresentado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Presentado;

    public override EstadoExpediente DevolverPorIncompleto() => EstadoExpediente.Borrador;

    public override EstadoExpediente Recibir() => EstadoExpediente.Recibido;

    public override IReadOnlyList<EstadoExpediente> Aceptar() => [EstadoExpediente.Recibido, EstadoExpediente.Derivado];
}
