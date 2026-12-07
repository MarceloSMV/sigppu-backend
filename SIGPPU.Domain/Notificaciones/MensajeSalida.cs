using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Notificaciones;

public readonly record struct MensajeSalidaId(Guid Valor)
{
    public static MensajeSalidaId Nuevo() => new(Guid.NewGuid());
}

public enum EstadoMensajeSalida
{
    Pendiente,
    Enviado,
    Fallido,
}

// Agregado del contexto Notificaciones: un correo en la bandeja de salida (patron Outbox, RF-24; anula D-16).
// Se guarda en la misma transaccion que el hecho del tramite que lo origina y un proceso en segundo plano lo envia
// despues, con reintentos. Al enviarse se borra el cuerpo (RN-16: no acumular datos personales); queda la constancia
// de a quien, que asunto y cuando. Si agota los intentos se conserva completo para poder reenviarlo.
public sealed class MensajeSalida : RaizAgregado<MensajeSalidaId>
{
    public const int MaximoIntentos = 5;

    public string Destinatario { get; private set; } = string.Empty;
    public string Asunto { get; private set; } = string.Empty;
    public string? Cuerpo { get; private set; }
    public EstadoMensajeSalida Estado { get; private set; }
    public int Intentos { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime ProximoIntento { get; private set; }
    public DateTime? FechaEnvio { get; private set; }

    // Solo el tipo de la falla (p. ej. SocketException), nunca el mensaje: puede traer datos del servidor o del destinatario.
    public string? UltimoError { get; private set; }

    private MensajeSalida()
    {
    }

    public static MensajeSalida Crear(string destinatario, string asunto, string cuerpo, DateTime ahoraUtc)
    {
        if (string.IsNullOrWhiteSpace(destinatario))
        {
            throw new ExcepcionDominio("El mensaje necesita un destinatario.");
        }

        if (string.IsNullOrWhiteSpace(asunto))
        {
            throw new ExcepcionDominio("El mensaje necesita un asunto.");
        }

        return new MensajeSalida
        {
            Id = MensajeSalidaId.Nuevo(),
            Destinatario = destinatario.Trim(),
            Asunto = asunto,
            Cuerpo = cuerpo,
            Estado = EstadoMensajeSalida.Pendiente,
            FechaCreacion = ahoraUtc,
            ProximoIntento = ahoraUtc,
        };
    }

    public bool ListoParaEnviar(DateTime ahoraUtc) => Estado == EstadoMensajeSalida.Pendiente && ProximoIntento <= ahoraUtc;

    public void RegistrarEnvio(DateTime ahoraUtc)
    {
        ExigirPendiente();
        Intentos++;
        Estado = EstadoMensajeSalida.Enviado;
        FechaEnvio = ahoraUtc;
        Cuerpo = null;
        UltimoError = null;
    }

    // Espera creciente entre intentos: 1, 2, 4 y 8 minutos; al quinto fallo el mensaje queda Fallido.
    public void RegistrarFallo(string tipoError, DateTime ahoraUtc)
    {
        ExigirPendiente();
        Intentos++;
        UltimoError = tipoError;

        if (Intentos >= MaximoIntentos)
        {
            Estado = EstadoMensajeSalida.Fallido;
            return;
        }

        ProximoIntento = ahoraUtc.AddMinutes(Math.Pow(2, Intentos - 1));
    }

    private void ExigirPendiente()
    {
        if (Estado != EstadoMensajeSalida.Pendiente)
        {
            throw new ExcepcionDominio("El mensaje ya no está pendiente de envío.");
        }
    }
}
