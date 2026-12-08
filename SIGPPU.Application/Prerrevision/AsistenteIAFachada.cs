using System.Text.Json;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;

namespace SIGPPU.Application.Prerrevision;

public class AsistenteIAFachada(IProveedorIA proveedor) : IAsistenteIA
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    // Cambio #56: la IA revisa el contenido por los mismos items de la guia con los que evalua el docente (la hoja de
    // revision de la comision), sin la caratula (RN-16). La ubicacion de cada hallazgo es el nombre de su item.
    private static string InstruccionesRevisionContenido(IReadOnlyList<string> items) =>
        "Eres un docente de la comision de practicas preprofesionales de Ingenieria de Sistemas y revisas el informe final " +
        "de un estudiante antes de que lo envie. Revisa SOLO el contenido (no el formato) segun estos items de la guia:\n" +
        string.Join("\n", items.Select(i => "- " + i)) + "\n" +
        "Para cada item, indica lo que falta, esta incompleto o esta mal redactado y que debe mejorar; si un item esta " +
        "bien, no escribas nada sobre el. Responde SOLO con un objeto JSON con la forma " +
        "{\"hallazgos\":[{\"ubicacion\":string,\"descripcion\":string,\"severidad\":\"Advertencia|Sugerencia\"}]}, donde " +
        "ubicacion es exactamente el nombre de uno de los items. Usa Advertencia si falta el item o su contenido no cumple " +
        "su proposito, y Sugerencia para mejoras. Escribe las descripciones en espanol, breves y concretas. " +
        "Si no hay hallazgos devuelve {\"hallazgos\":[]}.";

    public async Task<IReadOnlyList<HallazgoIADto>> RevisarContenidoAsync(
        string textoAnonimo, IReadOnlyList<string> items, CancellationToken cancelacion = default)
    {
        var respuesta = await proveedor.GenerarJsonAsync(
            InstruccionesRevisionContenido(items), "Texto del informe:\n\n" + textoAnonimo, cancelacion);
        if (string.IsNullOrWhiteSpace(respuesta))
        {
            return [];
        }

        var resultado = JsonSerializer.Deserialize<RespuestaHallazgos>(respuesta, Json);
        return resultado?.Hallazgos?
            .Where(h => !string.IsNullOrWhiteSpace(h.Descripcion))
            .Select(h => h with
            {
                // Si la IA no usa el nombre de un item, el hallazgo se atribuye a General.
                Ubicacion = items.FirstOrDefault(i => string.Equals(i, h.Ubicacion?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? "General",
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

    public async Task<string?> ResponderConsultaRequisitosAsync(
        string informacion, string pregunta, CancellationToken cancelacion = default)
    {
        var instrucciones =
            "Eres el asistente virtual de la Secretaria de la Escuela Profesional de Ingenieria de Sistemas de la UNTELS. " +
            "Orientas a los estudiantes sobre los requisitos y el tramite para obtener la constancia de practicas " +
            "preprofesionales. Responde SOLO con la informacion oficial que se te da; no inventes requisitos, montos, " +
            "plazos ni datos. Si la pregunta no trata de las practicas preprofesionales o del tramite (por ejemplo, cultura " +
            "general, otros cursos u otros temas), NO la respondas: di solo que unicamente puedes orientar sobre los requisitos " +
            "y el tramite de practicas preprofesionales. Si trata del tramite pero la informacion oficial no la responde, " +
            "responde: \"No tengo ese dato; consultalo en la Secretaria de la Escuela.\" Responde en espanol, de forma breve y clara " +
            "(maximo 5 oraciones o una lista corta), tuteando al estudiante. Responde SOLO con JSON: {\"respuesta\":string}.";

        var respuesta = await proveedor.GenerarJsonAsync(
            instrucciones, "Informacion oficial:\n" + informacion + "\n\nPregunta del estudiante:\n" + pregunta, cancelacion);
        if (string.IsNullOrWhiteSpace(respuesta))
        {
            return null;
        }

        using var json = JsonDocument.Parse(respuesta);
        return json.RootElement.ValueKind == JsonValueKind.Object
            && json.RootElement.EnumerateObject().FirstOrDefault(p => p.Name.Equals("respuesta", StringComparison.OrdinalIgnoreCase)) is { Value: var v }
            && v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString())
                ? v.GetString()!.Trim()
                : null;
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
