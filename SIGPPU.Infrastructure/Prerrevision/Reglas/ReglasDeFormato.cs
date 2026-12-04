using System.Text.Json;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Infrastructure.Prerrevision.Reglas;

internal sealed class ReglaFuente : IEstrategiaRegla
{
    public string Tipo => "Fuente";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var parametros = JsonSerializer.Deserialize<JsonElement>(regla.ParametrosJson);
        var fuenteEsperada = parametros.GetProperty("nombre").GetString() ?? "Arial";

        var numero = 0;
        foreach (var ejecucion in cuerpo.Descendants<Run>())
        {
            numero++;
            var fuente = ejecucion.RunProperties?.RunFonts?.Ascii?.Value;
            if (fuente is not null && !fuente.Equals(fuenteEsperada, StringComparison.OrdinalIgnoreCase))
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, $"Ejecucion de texto #{numero}", $"Se esperaba la fuente {fuenteEsperada} y se encontro {fuente}.",
                    Severidad.Error);
            }
        }
    }
}

internal sealed class ReglaTamanoFuente : IEstrategiaRegla
{
    public string Tipo => "TamanoFuente";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var parametros = JsonSerializer.Deserialize<JsonElement>(regla.ParametrosJson);
        var puntosEsperados = parametros.GetProperty("puntos").GetDecimal();
        var mediosPuntosEsperados = (puntosEsperados * 2).ToString("0");

        var numero = 0;
        foreach (var ejecucion in cuerpo.Descendants<Run>())
        {
            numero++;
            var tamano = ejecucion.RunProperties?.FontSize?.Val?.Value;
            if (tamano is not null && tamano != mediosPuntosEsperados)
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, $"Ejecucion de texto #{numero}",
                    $"Se esperaba un tamano de {puntosEsperados} pt y se encontro {decimal.Parse(tamano) / 2} pt.",
                    Severidad.Error);
            }
        }
    }
}

internal sealed class ReglaColorFuente : IEstrategiaRegla
{
    public string Tipo => "ColorFuente";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var parametros = JsonSerializer.Deserialize<JsonElement>(regla.ParametrosJson);
        var colorEsperado = parametros.GetProperty("valor").GetString() ?? "000000";

        var numero = 0;
        foreach (var ejecucion in cuerpo.Descendants<Run>())
        {
            numero++;
            var color = ejecucion.RunProperties?.Color?.Val?.Value;
            if (color is not null && !color.Equals("auto", StringComparison.OrdinalIgnoreCase)
                && !color.Equals(colorEsperado, StringComparison.OrdinalIgnoreCase))
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, $"Ejecucion de texto #{numero}", $"Se esperaba el color {colorEsperado} y se encontro {color}.",
                    Severidad.Advertencia);
            }
        }
    }
}

internal sealed class ReglaInterlineado : IEstrategiaRegla
{
    public string Tipo => "Interlineado";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var numero = 0;
        foreach (var parrafo in cuerpo.Elements<Paragraph>())
        {
            numero++;
            if (string.IsNullOrWhiteSpace(parrafo.InnerText))
            {
                continue;
            }

            var espaciado = parrafo.ParagraphProperties?.SpacingBetweenLines;
            if (espaciado is null)
            {
                continue;
            }

            if (espaciado.LineRule?.Value != LineSpacingRuleValues.Auto || espaciado.Line?.Value != "360")
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, $"Parrafo #{numero}", "El interlineado del parrafo no es 1.5 (360 unidades, regla Auto).",
                    Severidad.Advertencia);
            }
        }
    }
}

internal sealed class ReglaAlineacion : IEstrategiaRegla
{
    public string Tipo => "Alineacion";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var numero = 0;
        foreach (var parrafo in cuerpo.Elements<Paragraph>())
        {
            numero++;
            var esTitulo = parrafo.ParagraphProperties?.ParagraphStyleId?.Val?.Value?.StartsWith("Heading", StringComparison.OrdinalIgnoreCase)
                ?? false;
            if (string.IsNullOrWhiteSpace(parrafo.InnerText) || esTitulo)
            {
                continue;
            }

            var alineacion = parrafo.ParagraphProperties?.Justification?.Val?.Value;
            if (alineacion is not null && alineacion != JustificationValues.Both)
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, $"Parrafo #{numero}", "El parrafo de texto no esta justificado.", Severidad.Advertencia);
            }
        }
    }
}

internal sealed class ReglaMargenes : IEstrategiaRegla
{
    public string Tipo => "Margenes";

    public IEnumerable<Incumplimiento> Evaluar(Body cuerpo, ReglaPrerrevisionDto regla)
    {
        var parametros = JsonSerializer.Deserialize<JsonElement>(regla.ParametrosJson);
        var cm = parametros.GetProperty("cm").GetDecimal();
        var twipsEsperados = (int)Math.Round(cm / 2.54m * 1440);

        var margenes = cuerpo.Elements<SectionProperties>().FirstOrDefault()?.Elements<PageMargin>().FirstOrDefault();
        if (margenes is null)
        {
            yield break;
        }

        var valores = new (string Nombre, int? Valor)[]
        {
            ("superior", (int?)margenes.Top?.Value),
            ("inferior", (int?)margenes.Bottom?.Value),
            ("izquierdo", (int?)margenes.Left?.Value),
            ("derecho", (int?)margenes.Right?.Value),
        };

        foreach (var (nombre, valor) in valores)
        {
            if (valor is not null && Math.Abs(valor.Value - twipsEsperados) > 10)
            {
                yield return Incumplimiento.DeRegla(
                    regla.Id, $"Margen {nombre}", $"Se esperaban {cm} cm y se encontraron {valor / 1440.0 * 2.54:0.00} cm.",
                    Severidad.Error);
            }
        }
    }
}
