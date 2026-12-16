namespace SIGPPU.Domain.Tramite.Estados;

public sealed class EstadoBorrador : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Borrador;

    public override EstadoExpediente EditarArchivos() => Nombre;

    public override EstadoExpediente SolicitarPrerrevision() => Nombre;

    public override EstadoExpediente Enviar() => EstadoExpediente.Presentado;
}
