namespace SIGPPU.Domain.Tramite.Estados;

// El docente asignado evalua por puntos de la guia (RF-17, RN-09).
public sealed class EstadoAsignado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Asignado;

    public override EstadoExpediente SolicitarSugerenciaEvaluacion() => Nombre;

    // Cambio #49: solo aqui un docente tiene el expediente pendiente; reasignar no cambia de estado.
    public override EstadoExpediente Reasignar() => Nombre;

    public override EstadoExpediente EmitirInformeEvaluacion() => EstadoExpediente.EnVerificacionPresidente;
}
