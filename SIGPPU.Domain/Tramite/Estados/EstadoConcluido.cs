namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoConcluido : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Concluido;
}
