namespace SIGPPU.Domain.Tramite.Estados;

// Con la aprobacion firmada, Secretaria emite la constancia (RF-22, RN-14).
public sealed class EstadoAprobado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Aprobado;

    public override EstadoExpediente NotificarRecojoConstancia() => EstadoExpediente.Concluido;
}
