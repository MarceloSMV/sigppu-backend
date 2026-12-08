using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using SIGPPU.Application.Comun.Correo;
using SIGPPU.Application.Comun.Puertos;

namespace SIGPPU.Infrastructure.Comun.Notificaciones;

public class SmtpOpciones
{
    public const string Seccion = "Correo";

    public string Host { get; set; } = "smtp.gmail.com";

    public int Puerto { get; set; } = 587;

    public string Usuario { get; set; } = string.Empty;

    public string ContrasenaAplicacion { get; set; } = string.Empty;

    // Cambio #48: nombre visible del remitente (la direccion sigue siendo la cuenta institucional unica).
    public string NombreRemitente { get; set; } = "SIGPPU · Escuela de Ingeniería de Sistemas";

    // Direccion publica del sistema (frontend). Los botones del correo la usan para formar enlaces completos.
    public string UrlSistema { get; set; } = "http://localhost:4200";

    // Secretaria de la Escuela en Reply-To (o en copia con "Copia"), para que las respuestas le lleguen a ella.
    public string ModoSecretaria { get; set; } = "ReplyTo";

    public string CorreoSecretaria { get; set; } = string.Empty;
}

public class SmtpNotificador(IOptions<SmtpOpciones> opciones, ILogger<SmtpNotificador> logger) : IServicioNotificaciones
{
    private readonly SmtpOpciones _opciones = opciones.Value;
    private readonly ILogger<SmtpNotificador> _logger = logger;

    public async Task EnviarAsync(string destinatario, MensajeCorreo contenido, CancellationToken cancelacion = default)
    {
        var asunto = contenido.Asunto;
        // RN-16: el log no incluye direcciones de correo, credenciales ni codigos (los asuntos no llevan codigos).
        _logger.LogInformation("SMTP: enviando '{Asunto}' via {Host}:{Puerto}", asunto, _opciones.Host, _opciones.Puerto);

        var mensaje = Construir(destinatario, contenido);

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

    // multipart/alternative: el cliente muestra el HTML y, si no puede, el texto plano.
    public MimeMessage Construir(string destinatario, MensajeCorreo contenido)
    {
        var mensaje = new MimeMessage();
        mensaje.From.Add(new MailboxAddress(_opciones.NombreRemitente, _opciones.Usuario));
        mensaje.To.Add(MailboxAddress.Parse(destinatario));

        var secretaria = _opciones.CorreoSecretaria?.Trim();
        if (!string.IsNullOrEmpty(secretaria)
            && !secretaria.Equals(_opciones.Usuario, StringComparison.OrdinalIgnoreCase)
            && MailboxAddress.TryParse(secretaria, out var buzonSecretaria))
        {
            buzonSecretaria.Name = "Secretaría de la Escuela";
            if (_opciones.ModoSecretaria.Equals("Copia", StringComparison.OrdinalIgnoreCase))
            {
                mensaje.Cc.Add(buzonSecretaria);
            }
            else
            {
                mensaje.ReplyTo.Add(buzonSecretaria);
            }
        }

        mensaje.Subject = contenido.Asunto;
        mensaje.Body = new BodyBuilder
        {
            TextBody = contenido.ATextoPlano(_opciones.UrlSistema),
            HtmlBody = PlantillaCorreoHtml.Generar(contenido, _opciones.UrlSistema),
        }.ToMessageBody();
        return mensaje;
    }
}
