namespace SIGPPU.Domain.Tramite.Estados;

// El docente asignado evalua por puntos de la guia (RF-17, RN-09).
public sealed class EstadoAsignado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Asignado;

    public override EstadoExpediente SolicitarSugerenciaEvaluacion() => Nombre;

    public override EstadoExpediente EmitirInformeEvaluacion() => EstadoExpediente.EnVerificacionPresidente;
}
