namespace SIGPPU.Domain.Tramite.Estados;

// El presidente verifica: devuelve al docente, confirma observaciones o aprueba con doble firma (RF-18, RF-19, RN-10, RN-14).
public sealed class EstadoEnVerificacionPresidente : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.EnVerificacionPresidente;

    public override EstadoExpediente DevolverEvaluacionAlDocente() => EstadoExpediente.Asignado;

    public override EstadoExpediente ConfirmarObservaciones() => EstadoExpediente.Observado;

    public override EstadoExpediente Aprobar() => EstadoExpediente.Aprobado;
}
