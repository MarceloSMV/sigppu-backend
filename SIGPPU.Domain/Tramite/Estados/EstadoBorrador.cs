namespace SIGPPU.Domain.Tramite.Estados;

// El estudiante arma su expediente: carga y reemplaza archivos y lo envia a Secretaria (RF-07 a RF-09).
public sealed class EstadoBorrador : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Borrador;

    public override EstadoExpediente EditarArchivos() => Nombre;

    public override EstadoExpediente SolicitarPrerrevision() => Nombre;

    public override EstadoExpediente Enviar() => EstadoExpediente.Presentado;
}
