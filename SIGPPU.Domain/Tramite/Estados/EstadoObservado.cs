namespace SIGPPU.Domain.Tramite.Estados;

// Secretaria notifica la devolucion; el estudiante presenta la version corregida, que vuelve al docente (RF-20, RF-21, RN-08).
public sealed class EstadoObservado : EstadoExpedienteBase
{
    public override EstadoExpediente Nombre => EstadoExpediente.Observado;

    public override EstadoExpediente GestionarDevolucion() => Nombre;

    public override EstadoExpediente PresentarVersionCorregida() => EstadoExpediente.Asignado;
}
