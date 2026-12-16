namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoDerivado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Derivado;

    public override bool EsperaAsignacion => true;

    public override EstadoExpediente Asignar() => EstadoExpediente.Asignado;
}
