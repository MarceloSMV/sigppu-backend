using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using SIGPPU.Application.Comun.Puertos;

namespace SIGPPU.Infrastructure.Comun.Notificaciones;

public class SmtpOpciones
{
    public const string Seccion = "Correo";

    public string Host { get; set; } = "smtp.gmail.com";

    public int Puerto { get; set; } = 587;

    public string Usuario { get; set; } = string.Empty;

    public string ContrasenaAplicacion { get; set; } = string.Empty;
}

public class SmtpNotificador(IOptions<SmtpOpciones> opciones, ILogger<SmtpNotificador> logger) : IServicioNotificaciones
{
    private readonly SmtpOpciones _opciones = opciones.Value;
    private readonly ILogger<SmtpNotificador> _logger = logger;

    public async Task EnviarAsync(string destinatario, string asunto, string cuerpo, CancellationToken cancelacion = default)
    {
        // RN-16: el log no incluye direcciones de correo ni credenciales.
        _logger.LogInformation("SMTP: enviando '{Asunto}' via {Host}:{Puerto}", asunto, _opciones.Host, _opciones.Puerto);

        var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(_opciones.Usuario));
        mensaje.To.Add(MailboxAddress.Parse(destinatario));
        mensaje.Subject = asunto;
        mensaje.Body = new TextPart("plain") { Text = cuerpo };

        using var cliente = new SmtpClient();
        await cliente.ConnectAsync(_opciones.Host, _opciones.Puerto, SecureSocketOptions.StartTls, cancelacion);
        _logger.LogInformation("SMTP: Conexion establecida, autenticando...");
        // Desactivar XOAUTH2 para forzar autenticación USER/PASS con App Password
        cliente.AuthenticationMechanisms.Remove("XOAUTH2");
        await cliente.AuthenticateAsync(_opciones.Usuario, _opciones.ContrasenaAplicacion, cancelacion);
        _logger.LogInformation("SMTP: Autenticacion exitosa, enviando...");
        await cliente.SendAsync(mensaje, cancelacion);
        await cliente.DisconnectAsync(true, cancelacion);
        _logger.LogInformation("SMTP: correo '{Asunto}' enviado", asunto);
    }
}
