using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using SIGPPU.Application.Comun.Puertos;

namespace SIGPPU.Infrastructure.Comun.Notificaciones;

public class SmtpOpciones
{
    public const string Seccion = "Correo";

    public string Host { get; set; } = "smtp.gmail.com";

    public int Puerto { get; set; } = 587;

    public string Usuario { get; set; } = string.Empty;

    public string? Remitente { get; set; }

    public string ContrasenaAplicacion { get; set; } = string.Empty;

    public string? CorreoSecretaria { get; set; }
}

public class SmtpNotificador(SmtpOpciones opciones) : IServicioNotificaciones
{
    public async Task EnviarAsync(string destinatario, string asunto, string cuerpo, CancellationToken cancelacion = default)
    {
        var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(string.IsNullOrWhiteSpace(opciones.Remitente) ? opciones.Usuario : opciones.Remitente));
        mensaje.To.Add(MailboxAddress.Parse(destinatario));
        if (!string.IsNullOrWhiteSpace(opciones.CorreoSecretaria))
        {
            mensaje.ReplyTo.Add(MailboxAddress.Parse(opciones.CorreoSecretaria));
        }

        mensaje.Subject = asunto;
        mensaje.Body = new TextPart("plain") { Text = cuerpo };

        using var cliente = new SmtpClient();
        await cliente.ConnectAsync(opciones.Host, opciones.Puerto, SecureSocketOptions.StartTls, cancelacion);
        await cliente.AuthenticateAsync(opciones.Usuario, opciones.ContrasenaAplicacion, cancelacion);
        await cliente.SendAsync(mensaje, cancelacion);
        await cliente.DisconnectAsync(true, cancelacion);
    }
}
