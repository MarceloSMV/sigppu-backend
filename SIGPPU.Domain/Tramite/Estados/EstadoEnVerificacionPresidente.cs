namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoEnVerificacionPresidente : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.EnVerificacionPresidente;

    public override EstadoExpediente DevolverEvaluacionAlDocente() => EstadoExpediente.Asignado;

    public override EstadoExpediente ConfirmarObservaciones() => EstadoExpediente.Observado;

    public override EstadoExpediente Aprobar() => EstadoExpediente.Aprobado;
}
