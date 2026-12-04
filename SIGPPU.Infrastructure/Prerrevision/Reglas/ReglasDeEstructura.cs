using System.Text.Json;
using DocumentFormat.OpenXml.Drawing.Wordprocessing;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Infrastructure.Prerrevision.Reglas;

internal sealed class ReglaSeccionObligatoria : IEstrategiaRegla
{
    private static readonly Dictionary<string, string[]> PalabrasClavePorSeccion = new()
    {
        ["Indices"] = ["indice", "indice de tablas", "indice de figuras"],
        ["Introduccion"] = ["introduccion"],
        ["CapituloI"] = ["capitulo i", "1.1", "1.2", "1.3", "1.4", "1.5"],
        ["CapituloII"] = ["capitulo ii", "2.1", "2.1.1", "2.1.2", "2.1.3", "2.1.4", "2.1.5"],
        ["ConclusionesRecomendacionesReferenciasEvidenciasAnexos"] =
            ["conclusiones", "recomendaciones", "referencias", "evidencias", "anexos"],
    };

    public string Tipo => "SeccionObligatoria";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var parametros = JsonSerializer.Deserialize<JsonElement>(regla.ParametrosJson);
        var seccion = parametros.GetProperty("seccion").GetString() ?? string.Empty;

        if (!PalabrasClavePorSeccion.TryGetValue(seccion, out var palabrasClave))
        {
            yield break;
        }

        var textos = cuerpo.Elements<Paragraph>().Select(TextoParrafo.Normalizar).ToList();

        foreach (var palabra in palabrasClave)
        {
            var encontrada = textos.Any(texto => texto.Contains(palabra, StringComparison.OrdinalIgnoreCase));
            if (!encontrada)
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, seccion, $"No se encontro la subseccion obligatoria \"{palabra}\" de la seccion {seccion}.",
                    Severidad.Error);
            }
        }
    }
}

internal sealed class ReglaOrdenSecciones : IEstrategiaRegla
{
    private static readonly string[] OrdenEsperado =
        ["indice", "introduccion", "capitulo i", "capitulo ii", "conclusiones", "recomendaciones", "referencias", "evidencias", "anexos"];

    public string Tipo => "OrdenSecciones";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var textos = cuerpo.Elements<Paragraph>().Select(TextoParrafo.Normalizar).ToList();

        var ultimaPosicionEncontrada = -1;
        foreach (var seccion in OrdenEsperado)
        {
            var posicion = textos.FindIndex(texto => texto.Contains(seccion, StringComparison.OrdinalIgnoreCase));
            if (posicion < 0)
            {
                continue;
            }

            if (posicion < ultimaPosicionEncontrada)
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, seccion, $"La seccion \"{seccion}\" aparece fuera del orden establecido por la guia (§2.2).",
                    Severidad.Advertencia);
            }

            ultimaPosicionEncontrada = Math.Max(ultimaPosicionEncontrada, posicion);
        }
    }
}

internal sealed class ReglaTituloFigurasArriba : IEstrategiaRegla
{
    public string Tipo => "TituloFigurasArriba";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var parrafos = cuerpo.Elements<Paragraph>().ToList();

        for (var indice = 0; indice < parrafos.Count; indice++)
        {
            var parrafo = parrafos[indice];
            var tieneFigura = parrafo.Descendants<Inline>().Any() || parrafo.Descendants<Anchor>().Any();

            if (tieneFigura)
            {
                var anterior = indice > 0 ? TextoParrafo.Normalizar(parrafos[indice - 1]) : string.Empty;
                if (!anterior.StartsWith("figura", StringComparison.OrdinalIgnoreCase))
                {
                    yield return Incumplimiento.DeRegla(
                        regla.Id, $"Parrafo #{indice + 1}",
                        "La figura no tiene su numero y titulo inmediatamente encima (APA 7).", Severidad.Advertencia);
                }
            }
        }

        foreach (var tabla in cuerpo.Elements<Table>())
        {
            var anteriorElemento = tabla.PreviousSibling<Paragraph>();
            var texto = anteriorElemento is null ? string.Empty : TextoParrafo.Normalizar(anteriorElemento);
            if (!texto.StartsWith("tabla", StringComparison.OrdinalIgnoreCase))
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, "Tabla", "La tabla no tiene su numero y titulo inmediatamente encima (APA 7).", Severidad.Advertencia);
            }
        }
    }
}
