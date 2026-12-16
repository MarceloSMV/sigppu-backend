namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoAsignado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Asignado;

    public override EstadoExpediente SolicitarSugerenciaEvaluacion() => Nombre;

    public override EstadoExpediente Reasignar() => Nombre;

    public override EstadoExpediente EmitirInformeEvaluacion() => EstadoExpediente.EnVerificacionPresidente;
}
