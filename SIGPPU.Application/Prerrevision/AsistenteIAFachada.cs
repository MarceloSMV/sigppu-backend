using System.Text.Json;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;

namespace SIGPPU.Application.Prerrevision;

public class AsistenteIAFachada(IProveedorIA proveedor) : IAsistenteIA
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    private const string InstruccionesRevisionContenido =
        "Eres un revisor de informes academicos de practicas preprofesionales. Responde SOLO con un objeto JSON " +
        "con la forma {\"hallazgos\":[{\"ubicacion\":string,\"descripcion\":string,\"severidad\":\"Advertencia|Sugerencia\"}]}. " +
        "Evalua solo el contenido (no el formato): coherencia entre conclusiones y objetivos, redaccion en tercera persona " +
        "y que las referencias sean de los ultimos 5 anios. Escribe las descripciones en espanol, breves y concretas. " +
        "Si no hay hallazgos devuelve {\"hallazgos\":[]}.";

    public async Task<IReadOnlyList<HallazgoIADto>> RevisarContenidoAsync(string textoAnonimo, CancellationToken cancelacion = default)
    {
        var respuesta = await proveedor.GenerarJsonAsync(InstruccionesRevisionContenido, "Texto del informe:\n\n" + textoAnonimo, cancelacion);
        if (string.IsNullOrWhiteSpace(respuesta))
        {
            return [];
        }

        var resultado = JsonSerializer.Deserialize<RespuestaHallazgos>(respuesta, Json);
        return resultado?.Hallazgos?
            .Where(h => !string.IsNullOrWhiteSpace(h.Descripcion))
            .Select(h => h with
            {
                Ubicacion = string.IsNullOrWhiteSpace(h.Ubicacion) ? "General" : h.Ubicacion,
                Severidad = h.Severidad == "Advertencia" ? "Advertencia" : "Sugerencia",
            })
            .ToList() ?? [];
    }

    public async Task<SugerenciaEvaluacionDto> SugerirEvaluacionPuntoAsync(
        string puntoGuia, string textoSeccion, CancellationToken cancelacion = default)
    {
        var instrucciones =
            "Eres un docente que evalua un punto de un informe de practicas preprofesionales de Ingenieria de Sistemas. " +
            $"Punto de la guia a evaluar: \"{puntoGuia}\". Decide si el punto esta Correcto u Observado segun su contenido. " +
            "Responde SOLO con JSON: {\"resultado\":\"Correcto|Observado\",\"justificacion\":string}. " +
            "Si esta Observado, la justificacion es el comentario para el estudiante: en espanol, en una o dos oraciones, " +
            "citando lo que falta o lo que esta mal y que debe corregir; si esta Correcto, puede ir vacia.";

        var respuesta = await proveedor.GenerarJsonAsync(instrucciones, "Texto de la seccion:\n\n" + textoSeccion, cancelacion);
        var (resultado, justificacion) = LeerPropuesta(respuesta);
        return string.Equals(resultado, "Observado", StringComparison.OrdinalIgnoreCase)
            ? new SugerenciaEvaluacionDto("Observado", justificacion)
            : new SugerenciaEvaluacionDto("Correcto", null);
    }

    public async Task<ClasificacionAreaIADto> ClasificarAreaAsync(
        string textoAnonimo, IReadOnlyList<AreaCatalogoDto> areas, CancellationToken cancelacion = default)
    {
        var catalogo = string.Join("\n", areas.Select(a => $"- {a.Codigo}: {a.Nombre}. {a.Descripcion}"));
        var instrucciones =
            "Eres el presidente de una comision de practicas preprofesionales de Ingenieria de Sistemas. " +
            "Lee el informe y determina a que area de especializacion corresponden las practicas. Areas posibles (usa SOLO estos codigos):\n" +
            catalogo + "\n" +
            "Criterio: el area principal es aquella en la que se concentra la mayor parte de las actividades que el estudiante " +
            "realizo (lo que construyo, configuro o administro), no las herramientas de apoyo que menciona. Por ejemplo, " +
            "programar un sistema web que usa una base de datos es DESARROLLO; configurar switches y VLAN es REDES. " +
            "Primero escribe la justificacion (una o dos oraciones en espanol, citando las actividades del informe) y despues " +
            "elige los codigos coherentes con esa justificacion. Responde SOLO con JSON: " +
            "{\"justificacion\":string,\"areaPrincipal\":\"CODIGO\",\"areaSecundaria\":\"CODIGO o null\"," +
            "\"areaNuevaNombre\":\"string o null\",\"areaNuevaDescripcion\":\"string o null\"}. " +
            "areaSecundaria solo si una parte importante de las actividades corresponde claramente a otra area; si no, null. " +
            "Importante: compara las actividades con la DESCRIPCION de cada area. Si las actividades principales no estan " +
            "descritas en ninguna area, la respuesta correcta es OTRO: no fuerces un area parecida (por ejemplo, programar un " +
            "sistema web NO es infraestructura ni redes). " +
            "Cuando elijas OTRO, propone en areaNuevaNombre el nombre de una " +
            "nueva area de especializacion de Ingenieria de Sistemas que si describa las practicas (2 a 4 palabras, en espanol, " +
            "por ejemplo \"Inteligencia artificial\" o \"Gestion de proyectos\") y en areaNuevaDescripcion una oracion que la " +
            "describa. Si el area principal no es OTRO, ambos campos van en null.";

        var respuesta = await proveedor.GenerarJsonAsync(instrucciones, "Texto del informe:\n\n" + textoAnonimo, cancelacion);
        if (string.IsNullOrWhiteSpace(respuesta))
        {
            return new ClasificacionAreaIADto(null, null, null);
        }

        using var json = JsonDocument.Parse(respuesta);
        string? Texto(string nombre) =>
            json.RootElement.ValueKind == JsonValueKind.Object
            && json.RootElement.EnumerateObject().FirstOrDefault(p => p.Name.Equals(nombre, StringComparison.OrdinalIgnoreCase)) is { Value: var v }
            && v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString())
                ? v.GetString()!.Trim()
                : null;

        var secundaria = Texto("areaSecundaria");
        string? SinNulo(string? valor) => string.Equals(valor, "null", StringComparison.OrdinalIgnoreCase) ? null : valor;
        return new ClasificacionAreaIADto(
            Texto("areaPrincipal"),
            SinNulo(secundaria),
            Texto("justificacion"),
            SinNulo(Texto("areaNuevaNombre")),
            SinNulo(Texto("areaNuevaDescripcion")));
    }

    private sealed record RespuestaHallazgos(List<HallazgoIADto>? Hallazgos);

    // Los modelos pequenos a veces devuelven el numero como texto ("3") o con otras mayusculas: se lee con tolerancia.
    private static (string? Resultado, string? Justificacion) LeerPropuesta(string respuesta)
    {
        if (string.IsNullOrWhiteSpace(respuesta))
        {
            return (null, null);
        }

        using var json = JsonDocument.Parse(respuesta);
        string? Texto(string nombre) =>
            json.RootElement.EnumerateObject().FirstOrDefault(p => p.Name.Equals(nombre, StringComparison.OrdinalIgnoreCase)) is { Value: var v }
            && v.ValueKind is JsonValueKind.String or JsonValueKind.Number ? v.ToString().Trim() : null;

        var justificacion = Texto("justificacion");
        return (Texto("resultado"), string.IsNullOrWhiteSpace(justificacion) ? null : justificacion);
    }
}
