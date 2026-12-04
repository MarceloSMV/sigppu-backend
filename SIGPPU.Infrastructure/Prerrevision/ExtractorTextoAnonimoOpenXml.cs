using System.Text;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Packaging;
using SIGPPU.Application.Prerrevision.Puertos;

namespace SIGPPU.Infrastructure.Prerrevision;

public partial class ExtractorTextoAnonimoOpenXml : IExtractorTextoAnonimo
{
    public string ExtraerDespuesDeCaratula(Stream contenidoDocx)
    {
        using var documento = WordprocessingDocument.Open(contenidoDocx, false);
        var cuerpo = documento.MainDocumentPart?.Document.Body
            ?? throw new InvalidOperationException("El documento .docx no tiene cuerpo.");

        var parrafos = cuerpo.Elements<Paragraph>().ToList();
        var inicioDespuesDeCaratula = parrafos.FindIndex(EsEncabezadoDeNivelUno);
        var relevantes = inicioDespuesDeCaratula >= 0 ? parrafos.Skip(inicioDespuesDeCaratula) : parrafos;

        var texto = new StringBuilder();
        foreach (var parrafo in relevantes)
        {
            texto.AppendLine(parrafo.InnerText);
        }

        return Enmascarar(texto.ToString());
    }

    private static bool EsEncabezadoDeNivelUno(Paragraph parrafo) =>
        parrafo.ParagraphProperties?.ParagraphStyleId?.Val?.Value?.StartsWith("Heading1", StringComparison.OrdinalIgnoreCase) ?? false;

    private static string Enmascarar(string texto)
    {
        texto = ExpresionCorreo().Replace(texto, "[correo-oculto]");
        texto = ExpresionDocumentoIdentidad().Replace(texto, "[documento-oculto]");
        return texto;
    }

    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")]
    private static partial Regex ExpresionCorreo();

    [GeneratedRegex(@"\b\d{8}\b")]
    private static partial Regex ExpresionDocumentoIdentidad();
}
