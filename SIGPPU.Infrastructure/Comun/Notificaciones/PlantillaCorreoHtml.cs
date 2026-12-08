using System.Net;
using System.Text;
using SIGPPU.Application.Comun.Correo;

namespace SIGPPU.Infrastructure.Comun.Notificaciones;

// Cambio #48: convierte un MensajeCorreo en HTML con los colores de la escuela (docs/ESTILO_UNIVERSIDAD.md), sin logos
// ni imagenes. Se maqueta con tablas y estilos en linea porque Gmail y Outlook ignoran las hojas de estilo y el CSS
// moderno. Todo texto que viene del negocio se codifica (WebUtility.HtmlEncode) para que no inyecte HTML.
public static class PlantillaCorreoHtml
{
    private const string Azul = "#004A98";
    private const string AzulOscuro = "#030388";
    private const string Ambar = "#FFB222";
    private const string Lila = "#A2A2FC";
    private const string Texto = "#1f2937";
    private const string TextoSuave = "#6b7280";
    private const string Fuente = "Segoe UI, Roboto, Helvetica, Arial, sans-serif";

    public static string Generar(MensajeCorreo mensaje, string? urlSistema)
    {
        var html = new StringBuilder();
        html.Append($"""
            <!DOCTYPE html>
            <html lang="es">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>{C(mensaje.Asunto)}</title>
            </head>
            <body style="margin:0;padding:0;background-color:#eef1f6;">
            <div style="display:none;max-height:0;overflow:hidden;">{C(Resumen(mensaje))}</div>
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#eef1f6;">
            <tr><td align="center" style="padding:24px 12px;">
            <table role="presentation" width="600" cellpadding="0" cellspacing="0" border="0" style="width:100%;max-width:600px;background-color:#ffffff;border-radius:8px;overflow:hidden;border:1px solid #dde3ec;">
            <tr><td style="background-color:{Azul};padding:22px 32px;font-family:{Fuente};">
              <div style="font-size:24px;font-weight:700;color:#ffffff;letter-spacing:2px;">SIGPPU</div>
              <div style="font-size:12px;color:{Lila};margin-top:4px;">Prácticas Preprofesionales · Escuela Profesional de Ingeniería de Sistemas · UNTELS</div>
            </td></tr>
            <tr><td style="background-color:{Ambar};height:4px;line-height:4px;font-size:0;">&nbsp;</td></tr>
            <tr><td style="padding:32px 32px 8px 32px;font-family:{Fuente};color:{Texto};font-size:15px;line-height:1.6;">
              <h1 style="margin:0 0 18px 0;font-size:21px;line-height:1.3;color:{AzulOscuro};">{C(mensaje.Titulo)}</h1>
              <p style="margin:0 0 14px 0;">{C(string.IsNullOrWhiteSpace(mensaje.Saludo) ? "Hola:" : $"Hola, {mensaje.Saludo}:")}</p>
            """);

        foreach (var parrafo in mensaje.Parrafos)
        {
            html.Append($"""<p style="margin:0 0 14px 0;">{C(parrafo)}</p>""");
        }

        if (!string.IsNullOrWhiteSpace(mensaje.Codigo))
        {
            // Codigos cortos en grande y espaciados; tokens largos en letra fija y con corte de linea.
            var corto = mensaje.Codigo.Length <= 8;
            var estiloCodigo = corto
                ? "font-size:34px;letter-spacing:10px;font-weight:700;"
                : "font-size:14px;word-break:break-all;font-family:Consolas, 'Courier New', monospace;";
            html.Append($"""
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin:8px 0 20px 0;">
                <tr><td align="center" style="background-color:#f3f6fb;border:1px dashed {Azul};border-radius:8px;padding:18px 12px;">
                  <div style="{estiloCodigo}color:{AzulOscuro};">{C(mensaje.Codigo)}</div>
                """);
            if (!string.IsNullOrWhiteSpace(mensaje.NotaCodigo))
            {
                html.Append($"""<div style="font-size:13px;color:{TextoSuave};margin-top:8px;">{C(mensaje.NotaCodigo)}</div>""");
            }

            html.Append("</td></tr></table>");
        }

        if (mensaje.Datos.Count > 0)
        {
            html.Append("""<table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin:4px 0 20px 0;border-collapse:collapse;">""");
            foreach (var dato in mensaje.Datos)
            {
                html.Append($"""
                    <tr>
                      <td style="padding:8px 12px;border-bottom:1px solid #e5e9f0;font-size:13px;color:{TextoSuave};width:40%;">{C(dato.Etiqueta)}</td>
                      <td style="padding:8px 12px;border-bottom:1px solid #e5e9f0;font-size:14px;font-weight:600;color:{Texto};">{C(dato.Valor)}</td>
                    </tr>
                    """);
            }

            html.Append("</table>");
        }

        if (mensaje.Recuadro is { } recuadro)
        {
            var (borde, fondo) = recuadro.Estilo switch
            {
                EstiloRecuadro.Atencion => (Ambar, "#fff8e6"),
                EstiloRecuadro.Exito => ("#1e8e4e", "#eaf7ef"),
                _ => (Azul, "#eef4fb"),
            };
            html.Append($"""
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="margin:4px 0 20px 0;">
                <tr><td style="background-color:{fondo};border-left:5px solid {borde};border-radius:4px;padding:14px 18px;">
                  <div style="font-size:13px;font-weight:700;color:{AzulOscuro};text-transform:uppercase;letter-spacing:0.5px;margin-bottom:6px;">{C(recuadro.Titulo)}</div>
                  <div style="font-size:15px;color:{Texto};">{ConSaltos(recuadro.Texto)}</div>
                </td></tr></table>
                """);
        }

        if (mensaje.Lista.Count > 0)
        {
            html.Append("""<ol style="margin:0 0 20px 0;padding-left:22px;">""");
            foreach (var elemento in mensaje.Lista)
            {
                html.Append($"""<li style="margin-bottom:6px;">{C(elemento)}</li>""");
            }

            html.Append("</ol>");
        }

        if (mensaje.Botones.Count > 0)
        {
            html.Append("""<table role="presentation" cellpadding="0" cellspacing="0" border="0" style="margin:8px 0 24px 0;"><tr>""");
            foreach (var boton in mensaje.Botones)
            {
                var enlace = C(MensajeCorreo.EnlaceAbsoluto(urlSistema, boton.Ruta));
                var estilo = boton.Secundario
                    ? $"background-color:#ffffff;color:{Azul};border:2px solid {Azul};"
                    : $"background-color:{Azul};color:#ffffff;border:2px solid {Azul};";
                html.Append($"""
                    <td style="padding-right:10px;">
                      <a href="{enlace}" target="_blank" style="{estilo}display:inline-block;padding:12px 26px;border-radius:6px;font-family:{Fuente};font-size:15px;font-weight:600;text-decoration:none;">{C(boton.Texto)}</a>
                    </td>
                    """);
            }

            html.Append("</tr></table>");
        }

        if (!string.IsNullOrWhiteSpace(mensaje.Nota))
        {
            html.Append($"""<p style="margin:0 0 14px 0;font-size:13px;color:{TextoSuave};">{C(mensaje.Nota)}</p>""");
        }

        html.Append($"""
            </td></tr>
            <tr><td style="padding:20px 32px 28px 32px;font-family:{Fuente};border-top:1px solid #e5e9f0;">
              <p style="margin:0;font-size:12px;line-height:1.5;color:{TextoSuave};">{C(MensajeCorreo.PieDePagina)}</p>
            </td></tr>
            </table>
            </td></tr>
            </table>
            </body>
            </html>
            """);
        return html.ToString();
    }

    // Texto que algunos clientes muestran junto al asunto en la bandeja de entrada. Sin codigos (pueden quedar a la
    // vista en la notificacion del celular).
    private static string Resumen(MensajeCorreo mensaje) => mensaje.Parrafos.FirstOrDefault() ?? mensaje.Titulo;

    private static string C(string texto) => WebUtility.HtmlEncode(texto);

    private static string ConSaltos(string texto) => C(texto).Replace("\r\n", "\n").Replace("\n", "<br>");
}
