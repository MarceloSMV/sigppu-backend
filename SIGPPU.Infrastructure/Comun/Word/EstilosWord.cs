using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SIGPPU.Infrastructure.Comun.Word;

// Lectura de estilos de un .docx que no depende del idioma de Word (cambio #57). El identificador de un estilo cambia
// con el idioma ("Heading1" en ingles, "Ttulo1" en espanol), pero su nombre interno de los estilos integrados es
// siempre "heading 1"; tambien cuenta el nivel de esquema (outlineLvl). La alineacion efectiva considera la del
// parrafo y, si no tiene, la heredada de su estilo.
internal static partial class EstilosWord
{
    private static readonly ConditionalWeakTable<Styles, Dictionary<string, Style>> Cache = new();

    // Nivel del titulo (1 = capitulo), o null si el parrafo no es un titulo.
    public static int? NivelTitulo(Paragraph parrafo)
    {
        if (parrafo.ParagraphProperties?.OutlineLevel?.Val?.Value is { } nivelDirecto && nivelDirecto < 9)
        {
            return nivelDirecto + 1;
        }

        var estiloId = parrafo.ParagraphProperties?.ParagraphStyleId?.Val?.Value;
        if (estiloId is null)
        {
            return null;
        }

        var estilos = EstilosDe(parrafo);
        if (estilos is null)
        {
            // Sin tabla de estilos solo queda el identificador (ingles o espanol).
            return IdTitulo().Match(estiloId) is { Success: true } m ? int.Parse(m.Groups[1].Value) : null;
        }

        foreach (var estilo in Cadena(estilos, estiloId))
        {
            if (NombreTitulo().Match(estilo.StyleName?.Val?.Value ?? string.Empty) is { Success: true } porNombre)
            {
                return int.Parse(porNombre.Groups[1].Value);
            }

            if (estilo.StyleParagraphProperties?.OutlineLevel?.Val?.Value is { } nivel && nivel < 9)
            {
                return nivel + 1;
            }
        }

        return IdTitulo().Match(estiloId) is { Success: true } id ? int.Parse(id.Groups[1].Value) : null;
    }

    public static bool EsTitulo(Paragraph parrafo) => NivelTitulo(parrafo) is not null;

    // Posicion del primer titulo de nivel 1 en la lista: lo anterior es la caratula. -1 si no hay ninguno.
    public static int InicioDespuesDeCaratula(IReadOnlyList<Paragraph> parrafos)
    {
        for (var i = 0; i < parrafos.Count; i++)
        {
            if (NivelTitulo(parrafos[i]) == 1)
            {
                return i;
            }
        }

        return -1;
    }

    // Alineacion que ve el lector: la del parrafo o la de su estilo (y los estilos en que se basa); izquierda si nada la fija.
    public static JustificationValues Alineacion(Paragraph parrafo)
    {
        if (parrafo.ParagraphProperties?.Justification?.Val?.Value is { } directa)
        {
            return directa;
        }

        var estiloId = parrafo.ParagraphProperties?.ParagraphStyleId?.Val?.Value;
        if (estiloId is not null && EstilosDe(parrafo) is { } estilos)
        {
            foreach (var estilo in Cadena(estilos, estiloId))
            {
                if (estilo.StyleParagraphProperties?.Justification?.Val?.Value is { } heredada)
                {
                    return heredada;
                }
            }
        }

        return JustificationValues.Left;
    }

    public static bool EsCentrado(Paragraph parrafo) => Alineacion(parrafo) == JustificationValues.Center;

    // Izquierda: tambien "start" y justificado (una linea justificada se ve alineada a la izquierda).
    public static bool EsIzquierda(Paragraph parrafo)
    {
        var alineacion = Alineacion(parrafo);
        return alineacion == JustificationValues.Left || alineacion == JustificationValues.Start || alineacion == JustificationValues.Both;
    }

    // Imagen insertada (DrawingML) o antigua (VML).
    public static bool TieneImagen(Paragraph parrafo) =>
        parrafo.Descendants<Drawing>().Any() || parrafo.Descendants<Picture>().Any();

    private static Styles? EstilosDe(Paragraph parrafo) =>
        parrafo.Ancestors<Document>().FirstOrDefault()?.MainDocumentPart?.StyleDefinitionsPart?.Styles;

    // El estilo y aquellos en que se basa, del mas cercano al mas general (con tope por si hay ciclos).
    private static IEnumerable<Style> Cadena(Styles estilos, string estiloId)
    {
        var porId = Cache.GetValue(estilos, s => s.Elements<Style>()
            .Where(e => e.StyleId?.Value is not null)
            .GroupBy(e => e.StyleId!.Value!)
            .ToDictionary(g => g.Key, g => g.First()));

        var actual = estiloId;
        for (var paso = 0; paso < 10 && actual is not null && porId.TryGetValue(actual, out var estilo); paso++)
        {
            yield return estilo;
            actual = estilo.BasedOn?.Val?.Value;
        }
    }

    [GeneratedRegex(@"^heading\s*(\d)$", RegexOptions.IgnoreCase)]
    private static partial Regex NombreTitulo();

    [GeneratedRegex(@"^(?:Heading|Ttulo|Titulo|Título)(\d)$", RegexOptions.IgnoreCase)]
    private static partial Regex IdTitulo();
}
