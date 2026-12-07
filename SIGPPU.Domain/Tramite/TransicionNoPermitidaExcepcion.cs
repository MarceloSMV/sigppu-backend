namespace SIGPPU.Domain.Tramite;

// Operacion que el estado actual del expediente no admite (patron State). La API la traduce a HTTP 409.
public class TransicionNoPermitidaExcepcion(EstadoExpediente estado, string operacion)
    : Exception($"No se puede {operacion} cuando el expediente está en estado {estado}.")
{
    public EstadoExpediente Estado { get; } = estado;

    public string Operacion { get; } = operacion;
}
