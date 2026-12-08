using SIGPPU.Application.Comun.Correo;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Notificaciones.Contratos;
using SIGPPU.Application.Notificaciones.Puertos;
using SIGPPU.Domain.Notificaciones;

namespace SIGPPU.Application.Notificaciones;

public class BandejaSalidaServicio(IMensajeSalidaRepositorio mensajes, IRelojSistema reloj) : IBandejaSalida
{
    // Solo agrega al contexto: lo confirma quien guarda la transaccion en curso (el tramite que origino el aviso).
    public void Encolar(string? destinatario, MensajeCorreo mensaje)
    {
        if (string.IsNullOrWhiteSpace(destinatario))
        {
            return;
        }

        mensajes.Agregar(MensajeSalida.Crear(destinatario, mensaje.Asunto, mensaje.Serializar(), reloj.UtcAhora));
    }
}
