namespace SIGPPU.Domain.Tramite.Estados;

// Espera que el presidente asigne un docente de la comision (RF-15, RN-07).
public sealed class EstadoDerivado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Derivado;

    public override bool EsperaAsignacion => true;

    public override EstadoExpediente Asignar() => EstadoExpediente.Asignado;
}
