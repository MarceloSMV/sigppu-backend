namespace SIGPPU.Domain.Tramite.Estados;

public static class EstadoExpedienteFabrica
{
    public static IEstadoExpediente Obtener(EstadoExpediente nombre) => nombre switch
    {
        EstadoExpediente.Borrador => new EstadoBorrador(),
        EstadoExpediente.Presentado => new EstadoPresentado(),
        EstadoExpediente.Recibido => new EstadoRecibido(),
        EstadoExpediente.Derivado => new EstadoDerivado(),
        EstadoExpediente.Asignado => new EstadoAsignado(),
        EstadoExpediente.EnVerificacionPresidente => new EstadoEnVerificacionPresidente(),
        EstadoExpediente.Observado => new EstadoObservado(),
        EstadoExpediente.Aprobado => new EstadoAprobado(),
        EstadoExpediente.Concluido => new EstadoConcluido(),
        _ => throw new ArgumentOutOfRangeException(nameof(nombre), nombre, "Estado de expediente no reconocido."),
    };
}
