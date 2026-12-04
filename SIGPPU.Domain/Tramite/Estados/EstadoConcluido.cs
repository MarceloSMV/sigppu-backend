namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoConcluido : IEstadoExpediente
{
    public EstadoExpediente Nombre => EstadoExpediente.Concluido;

    public IReadOnlyCollection<EstadoExpediente> TransicionesPermitidas => [];
}
