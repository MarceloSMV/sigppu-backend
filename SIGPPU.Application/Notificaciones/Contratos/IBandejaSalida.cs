using SIGPPU.Application.Comun.Correo;

namespace SIGPPU.Application.Notificaciones.Contratos;

// Contrato publicado del contexto Notificaciones: los demas contextos encolan correos aqui; nunca los envian.
// El mensaje se guarda en la misma transaccion del que lo encola (patron Outbox) y sale despues, con reintentos.
public interface IBandejaSalida
{
    // Sin destinatario (usuario sin correo) no se encola nada.
    void Encolar(string? destinatario, MensajeCorreo mensaje);
}
