namespace SIGPPU.Domain.Tramite.Estados;

// Estado final: ninguna operacion esta permitida.
public sealed class EstadoConcluido : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Concluido;
}
