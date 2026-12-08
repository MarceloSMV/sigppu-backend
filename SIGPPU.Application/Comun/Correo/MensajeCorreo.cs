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

// Un dato en la tabla del correo, p. ej. "Estudiante" -> "Ana Torres (1111111111)".
public sealed record DatoCorreo(string Etiqueta, string Valor);

// Texto destacado en un recuadro de color (motivo de una devolucion, aviso de seguridad...).
public sealed record RecuadroCorreo(string Titulo, string Texto, EstiloRecuadro Estilo = EstiloRecuadro.Informacion);

// Boton con enlace. Ruta relativa al sistema ("/login", "/api/..."): el adaptador de correo le antepone la direccion
// publica configurada (Correo:UrlSistema), porque un enlace relativo no abre nada desde un correo.
public sealed record BotonCorreo(string Texto, string Ruta, bool Secundario = false);

// Cambio #48: contenido estructurado de un correo. Los casos de uso dicen QUE comunicar; el adaptador SMTP decide COMO
// se ve (HTML con los colores de la escuela + texto plano alternativo). Asi ningun caso de uso escribe HTML.
public sealed record MensajeCorreo
{
    public required string Asunto { get; init; }
    public required string Titulo { get; init; }

    // Nombre para el saludo ("Hola, Ana:"); sin nombre se usa un saludo general.
    public string? Saludo { get; init; }
    public IReadOnlyList<string> Parrafos { get; init; } = [];

    // Codigo de 6 digitos (o token) que se muestra en grande, con su nota de vigencia.
    public string? Codigo { get; init; }
    public string? NotaCodigo { get; init; }

    public IReadOnlyList<DatoCorreo> Datos { get; init; } = [];
    public RecuadroCorreo? Recuadro { get; init; }
    public IReadOnlyList<string> Lista { get; init; } = [];
    public IReadOnlyList<BotonCorreo> Botones { get; init; } = [];

    // Texto pequeno al final del cuerpo (p. ej. "Si no lo solicitaste, ignora este mensaje").
    public string? Nota { get; init; }

    public const string PieDePagina =
        "Este es un mensaje automático del Sistema de Gestión de Prácticas Preprofesionales (SIGPPU) de la Escuela " +
        "Profesional de Ingeniería de Sistemas – UNTELS. Si tienes consultas, comunícate con la Secretaría de la Escuela.";

    // Todos los asuntos empiezan igual para reconocerlos en la bandeja de entrada.
    public static string ConAsunto(string asunto) => $"SIGPPU · {asunto}";

    public static string EnlaceAbsoluto(string? urlSistema, string ruta) =>
        string.IsNullOrWhiteSpace(urlSistema) || ruta.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            ? ruta
            : urlSistema.TrimEnd('/') + "/" + ruta.TrimStart('/');

    // Version en texto plano (parte alternativa del correo, para clientes que no muestran HTML).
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

    // La bandeja de salida guarda el mensaje como JSON en su columna "cuerpo" y lo reconstruye al enviarlo.
    public string Serializar() => JsonSerializer.Serialize(this, OpcionesJson);

    // Los mensajes encolados antes del cambio #48 tienen el cuerpo en texto plano: se envian con el mismo formato,
    // un parrafo por bloque de texto.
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
