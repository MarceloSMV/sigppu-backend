using System.Text.Json;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Infrastructure.Prerrevision.Reglas;

internal sealed class ReglaFuente : ReglaPorFragmento
{
    public override string Tipo => "Fuente";

    protected override Severidad Severidad => Severidad.Error;

    protected override string Describir(JsonElement parametros) => $"Fuente {Texto(parametros, "nombre", "Arial")}";

    protected override string? Verificar(RunProperties? propiedades, JsonElement parametros)
    {
        var esperada = Texto(parametros, "nombre", "Arial");
        var fuente = propiedades?.RunFonts?.Ascii?.Value;
        return fuente is not null && !fuente.Equals(esperada, StringComparison.OrdinalIgnoreCase)
            ? $"Usa la fuente {fuente}; la guia pide {esperada}."
            : null;
    }
}

internal sealed class ReglaTamanoFuente : ReglaPorFragmento
{
    public override string Tipo => "TamanoFuente";

    protected override Severidad Severidad => Severidad.Error;

    protected override bool RevisaCaratula => false;

    protected override string Describir(JsonElement parametros) => $"Tamano de letra {Numero(parametros, "puntos", 11):0.#} pt";

    protected override string? Verificar(RunProperties? propiedades, JsonElement parametros)
    {
        var puntos = Numero(parametros, "puntos", 11);
        var tamano = propiedades?.FontSize?.Val?.Value;
        return tamano is not null && tamano != (puntos * 2).ToString("0")
            ? $"Usa letra de {decimal.Parse(tamano) / 2:0.#} pt; la guia pide {puntos:0.#} pt."
            : null;
    }
}

internal sealed class ReglaColorFuente : ReglaPorFragmento
{
    public override string Tipo => "ColorFuente";

    protected override Severidad Severidad => Severidad.Advertencia;

    protected override string Describir(JsonElement parametros) =>
        Texto(parametros, "valor", "000000") == "000000" ? "Texto en color negro" : $"Texto en color #{Texto(parametros, "valor", "000000")}";

    protected override string? Verificar(RunProperties? propiedades, JsonElement parametros)
    {
        var esperado = Texto(parametros, "valor", "000000");
        var color = propiedades?.Color?.Val?.Value;
        return color is not null && !color.Equals("auto", StringComparison.OrdinalIgnoreCase)
            && !color.Equals(esperado, StringComparison.OrdinalIgnoreCase)
            ? $"Texto en color #{color}; la guia pide #{esperado}."
            : null;
    }
}

internal sealed class ReglaInterlineado : ReglaPorParrafo
{
    public override string Tipo => "Interlineado";

    protected override Severidad Severidad => Severidad.Advertencia;

    protected override string Describir(JsonElement parametros) => $"Interlineado {Numero(parametros, "valor", 1.5m):0.0#}";

    protected override string? Verificar(Paragraph parrafo, JsonElement parametros)
    {
        var valor = Numero(parametros, "valor", 1.5m);
        var espaciado = parrafo.ParagraphProperties?.SpacingBetweenLines;
        if (espaciado is null)
        {
            return null;
        }

        var esperado = ((int)Math.Round(valor * 240)).ToString();
        if (espaciado.LineRule?.Value == LineSpacingRuleValues.Auto && espaciado.Line?.Value == esperado)
        {
            return null;
        }

        var actual = espaciado.LineRule?.Value == LineSpacingRuleValues.Auto && int.TryParse(espaciado.Line?.Value, out var lineas)
            ? $"{lineas / 240m:0.0#}"
            : "exacto o minimo";
        return $"Interlineado {actual}; la guia pide {valor:0.0#}.";
    }
}

internal sealed class ReglaAlineacion : ReglaPorParrafo
{
    private static readonly Dictionary<string, JustificationValues> Alineaciones = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Justificado"] = JustificationValues.Both,
        ["Izquierda"] = JustificationValues.Left,
        ["Centrado"] = JustificationValues.Center,
        ["Derecha"] = JustificationValues.Right,
    };

    public override string Tipo => "Alineacion";

    protected override Severidad Severidad => Severidad.Advertencia;

    protected override string Describir(JsonElement parametros) => $"Texto {Texto(parametros, "valor", "Justificado").ToLowerInvariant()}";

    protected override string? Verificar(Paragraph parrafo, JsonElement parametros)
    {
        if (TextoParrafo.EsTitulo(parrafo))
        {
            return null;
        }

        var nombre = Texto(parametros, "valor", "Justificado");
        var esperada = Alineaciones.GetValueOrDefault(nombre, JustificationValues.Both);
        var alineacion = parrafo.ParagraphProperties?.Justification?.Val?.Value;
        return alineacion is not null && alineacion != esperada
            ? $"El parrafo no esta {nombre.ToLowerInvariant()}."
            : null;
    }
}

internal sealed class ReglaMargenes : ReglaBase
{
    public override string Tipo => "Margenes";

    protected override string Describir(JsonElement parametros) => $"Margenes de {Numero(parametros, "cm", 2.54m):0.0#} cm";

    protected override IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, JsonElement parametros)
    {
        var cm = Numero(parametros, "cm", 2.54m);
        var twipsEsperados = (int)Math.Round(cm / 2.54m * 1440);

        var margenes = documento.Cuerpo.Elements<SectionProperties>().FirstOrDefault()?.Elements<PageMargin>().FirstOrDefault();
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
                yield return new HallazgoRegla(
                    $"Margen {nombre}", $"Margen {nombre} de {valor / 1440.0 * 2.54:0.00} cm; la guia pide {cm:0.0#} cm.",
                    Severidad.Error, null);
            }
        }
    }
}
