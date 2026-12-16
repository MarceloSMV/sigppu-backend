using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SIGPPU.Application.Comun.Correo;

public enum EstiloRecuadro
{
    Informacion,
    Atencion,
    Exito,
}

public sealed record DatoCorreo(string Etiqueta, string Valor);

public sealed record RecuadroCorreo(string Titulo, string Texto, EstiloRecuadro Estilo = EstiloRecuadro.Informacion);

// Boton con enlace. Ruta relativa al sistema ("/login", "/api/..."): el adaptador de correo le antepone la direccion
// publica configurada (Correo:UrlSistema), porque un enlace relativo no abre nada desde un correo.
public sealed record BotonCorreo(string Texto, string Ruta, bool Secundario = false);

public sealed record MensajeCorreo
{
    public required string Asunto { get; init; }
    public required string Titulo { get; init; }

    public string? Saludo { get; init; }
    public IReadOnlyList<string> Parrafos { get; init; } = [];

    public string? Codigo { get; init; }
    public string? NotaCodigo { get; init; }

    public IReadOnlyList<DatoCorreo> Datos { get; init; } = [];
    public RecuadroCorreo? Recuadro { get; init; }
    public IReadOnlyList<string> Lista { get; init; } = [];
    public IReadOnlyList<BotonCorreo> Botones { get; init; } = [];

    public string? Nota { get; init; }

    public const string PieDePagina =
        "Este es un mensaje automático del Sistema de Gestión de Prácticas Preprofesionales (SIGPPU) de la Escuela " +
        "Profesional de Ingeniería de Sistemas – UNTELS. Si tienes consultas, comunícate con la Secretaría de la Escuela.";

    public static string ConAsunto(string asunto) => $"SIGPPU · {asunto}";

    public static string EnlaceAbsoluto(string? urlSistema, string ruta) =>
        string.IsNullOrWhiteSpace(urlSistema) || ruta.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            ? ruta
            : urlSistema.TrimEnd('/') + "/" + ruta.TrimStart('/');

    public string ATextoPlano(string? urlSistema)
    {
        var texto = new StringBuilder();
        texto.AppendLine(Titulo.ToUpperInvariant()).AppendLine();
        texto.AppendLine(string.IsNullOrWhiteSpace(Saludo) ? "Hola:" : $"Hola, {Saludo}:").AppendLine();

        foreach (var parrafo in Parrafos)
        {
            texto.AppendLine(parrafo).AppendLine();
        }

        if (!string.IsNullOrWhiteSpace(Codigo))
        {
            texto.AppendLine($"    {Codigo}");
            if (!string.IsNullOrWhiteSpace(NotaCodigo))
            {
                texto.AppendLine($"    ({NotaCodigo})");
            }

            texto.AppendLine();
        }

        foreach (var dato in Datos)
        {
            texto.AppendLine($"{dato.Etiqueta}: {dato.Valor}");
        }

        if (Datos.Count > 0)
        {
            texto.AppendLine();
        }

        if (Recuadro is not null)
        {
            texto.AppendLine($"{Recuadro.Titulo}:").AppendLine(Recuadro.Texto).AppendLine();
        }

        foreach (var elemento in Lista)
        {
            texto.AppendLine($"  - {elemento}");
        }

        if (Lista.Count > 0)
        {
            texto.AppendLine();
        }

        foreach (var boton in Botones)
        {
            texto.AppendLine($"{boton.Texto}: {EnlaceAbsoluto(urlSistema, boton.Ruta)}");
        }

        if (Botones.Count > 0)
        {
            texto.AppendLine();
        }

        if (!string.IsNullOrWhiteSpace(Nota))
        {
            texto.AppendLine(Nota).AppendLine();
        }

        texto.AppendLine("—").AppendLine(PieDePagina);
        return texto.ToString();
    }

    private static readonly JsonSerializerOptions OpcionesJson = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        // Tildes y signos legibles en la base (no ó); el JSON nunca se inserta en una pagina web.
        Encoder = JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All),
        Converters = { new JsonStringEnumConverter() },
    };

    public string Serializar() => JsonSerializer.Serialize(this, OpcionesJson);

    public static MensajeCorreo Deserializar(string asunto, string? cuerpo)
    {
        if (cuerpo is { Length: > 0 } && cuerpo.TrimStart().StartsWith('{'))
        {
            try
            {
                var mensaje = JsonSerializer.Deserialize<MensajeCorreo>(cuerpo, OpcionesJson);
                if (mensaje is not null)
                {
                    return mensaje;
                }
            }
            catch (JsonException)
            {
                // Texto plano que empieza con llave: se trata como mensaje antiguo.
            }
        }

        return new MensajeCorreo
        {
            Asunto = asunto,
            Titulo = asunto.Replace("SIGPPU:", string.Empty).Trim(),
            Parrafos = (cuerpo ?? string.Empty)
                .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
        };
    }
}
