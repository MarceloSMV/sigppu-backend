namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoAprobado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Aprobado;

    public override EstadoExpediente NotificarRecojoConstancia() => EstadoExpediente.Concluido;
}
