using System.Text;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Packaging;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Infrastructure.Comun.Word;

namespace SIGPPU.Infrastructure.Prerrevision;

public partial class ExtractorTextoAnonimoOpenXml : IExtractorTextoAnonimo
{
    public string ExtraerDespuesDeCaratula(Stream contenidoDocx)
    {
        using var documento = WordprocessingDocument.Open(contenidoDocx, false);
        var cuerpo = documento.MainDocumentPart?.Document.Body
            ?? throw new InvalidOperationException("El documento .docx no tiene cuerpo.");

        // RN-16: la caratula (lo anterior al primer titulo de nivel 1) nunca va a la IA. Si no se puede ubicar donde
        // termina, no se envia nada (vacio): la prerrevision pasa a modalidad Manual (cambio #57).
        var parrafos = cuerpo.Elements<Paragraph>().ToList();
        var inicioDespuesDeCaratula = EstilosWord.InicioDespuesDeCaratula(parrafos);
        if (inicioDespuesDeCaratula < 0)
        {
            return string.Empty;
        }

        var relevantes = parrafos.Skip(inicioDespuesDeCaratula);

        var texto = new StringBuilder();
        foreach (var parrafo in relevantes)
        {
            texto.AppendLine(parrafo.InnerText);
        }

        return Enmascarar(texto.ToString());
    }

    public string ExtraerSeccion(Stream contenidoDocx, IReadOnlyList<string> inicios, IReadOnlyList<string> limites, int maximoCaracteres)
    {
        using var documento = WordprocessingDocument.Open(contenidoDocx, false);
        var cuerpo = documento.MainDocumentPart?.Document.Body
            ?? throw new InvalidOperationException("El documento .docx no tiene cuerpo.");

        var parrafos = cuerpo.Elements<Paragraph>().ToList();
        var desde = EstilosWord.InicioDespuesDeCaratula(parrafos);
        if (desde < 0)
        {
            return string.Empty; // sin el fin de la caratula no se envia nada a la IA (RN-16)
        }

        var textos = parrafos.Select(Reglas.TextoParrafo.Normalizar).ToList();

        // Con y sin la numeracion del titulo: "1.2. Alcance y limitaciones" empieza con "Alcance y limitaciones" (cambio #56).
        var sinNumeracion = textos.Select(Reglas.TextoParrafo.SinNumeracion).ToList();
        bool Empieza(int indice, IReadOnlyList<string> palabras) =>
            palabras.Any(palabra => Reglas.TextoParrafo.EmpiezaCon(textos[indice], palabra)
                || Reglas.TextoParrafo.EmpiezaCon(sinNumeracion[indice], palabra));

        var candidatos = Enumerable.Range(desde, parrafos.Count - desde).Where(i => Empieza(i, inicios)).ToList();
        if (candidatos.Count == 0)
        {
            return string.Empty;
        }

        var inicio = candidatos.FirstOrDefault(i => Reglas.TextoParrafo.EsTitulo(parrafos[i]), candidatos[0]);
        var nivelInicio = Reglas.TextoParrafo.NivelTitulo(parrafos[inicio]);
        var texto = new StringBuilder();
        for (var indice = inicio; indice < parrafos.Count; indice++)
        {
            // La seccion termina en el titulo de otro punto o en el siguiente titulo de su mismo nivel o superior
            // ("1.2 Alcance" termina en "1.3 ..." o en "CAPITULO II"); sus subtitulos se incluyen.
            if (indice > inicio && (Empieza(indice, limites)
                || (nivelInicio is { } nivel && Reglas.TextoParrafo.NivelTitulo(parrafos[indice]) is { } otro && otro <= nivel)))
            {
                break;
            }

            texto.AppendLine(parrafos[indice].InnerText);
            if (texto.Length >= maximoCaracteres)
            {
                break;
            }
        }

        var resultado = Enmascarar(texto.ToString());
        return resultado.Length <= maximoCaracteres ? resultado : resultado[..maximoCaracteres];
    }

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
