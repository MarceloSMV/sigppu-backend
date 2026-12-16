namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoObservado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Observado;

    public override EstadoExpediente GestionarDevolucion() => Nombre;

    public override EstadoExpediente PresentarVersionCorregida() => EstadoExpediente.Asignado;
}
