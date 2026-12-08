using System.Text.Json;
using DocumentFormat.OpenXml.Drawing.Wordprocessing;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Infrastructure.Prerrevision.Reglas;

// Parametros: {"seccion":"CapituloI","nombre":"Capitulo I","subtitulos":["capitulo i","1.1",...]}.
// Cada subtitulo debe iniciar algun parrafo del informe.
internal sealed class ReglaSeccionObligatoria : ReglaBase
{
    public override string Tipo => "SeccionObligatoria";

    protected override string Describir(JsonElement parametros) =>
        $"Seccion {Nombre(parametros)}: {string.Join(", ", Subtitulos(parametros))}";

    protected override IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, JsonElement parametros)
    {
        var textos = documento.Parrafos.Select(TextoParrafo.Normalizar).ToList();

        foreach (var subtitulo in Subtitulos(parametros))
        {
            if (!textos.Any(texto => TextoParrafo.EmpiezaCon(texto, subtitulo)))
            {
                yield return new HallazgoRegla(
                    Nombre(parametros), $"Falta el apartado \"{subtitulo}\" de la seccion {Nombre(parametros)}.", Severidad.Error, null);
            }
        }
    }

    private static string Nombre(JsonElement parametros) => Texto(parametros, "nombre", Texto(parametros, "seccion", "sin nombre"));

    private static IReadOnlyList<string> Subtitulos(JsonElement parametros)
    {
        var subtitulos = Lista(parametros, "subtitulos");
        return subtitulos.Count > 0 ? subtitulos : [Texto(parametros, "seccion", string.Empty)];
    }
}

// Parametros: {"orden":["indice","introduccion","capitulo i",...]}.
internal sealed class ReglaOrdenSecciones : ReglaBase
{
    private static readonly string[] OrdenPredeterminado =
        ["indice", "introduccion", "capitulo i", "capitulo ii", "conclusiones", "recomendaciones", "referencias", "evidencias", "anexos"];

    public override string Tipo => "OrdenSecciones";

    protected override string Describir(JsonElement parametros) => "Orden de las secciones segun la guia";

    protected override IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, JsonElement parametros)
    {
        var orden = Lista(parametros, "orden");
        var textos = documento.Parrafos.Select(TextoParrafo.Normalizar).ToList();

        var ultimaPosicion = -1;
        string? anterior = null;
        foreach (var seccion in orden.Count > 0 ? orden : OrdenPredeterminado)
        {
            var posicion = textos.FindIndex(texto => TextoParrafo.EmpiezaCon(texto, seccion));
            if (posicion < 0)
            {
                continue;
            }

            if (posicion < ultimaPosicion)
            {
                var parrafo = documento.Parrafos[posicion];
                yield return new HallazgoRegla(
                    documento.Ubicar(parrafo), $"\"{seccion}\" debe ir despues de \"{anterior}\".", Severidad.Advertencia, parrafo);
            }
            else
            {
                ultimaPosicion = posicion;
                anterior = seccion;
            }
        }
    }
}

internal sealed class ReglaTituloFigurasArriba : ReglaBase
{
    public override string Tipo => "TituloFigurasArriba";

    protected override string Describir(JsonElement parametros) => "Tablas y figuras con numero y titulo encima (APA 7)";

    protected override IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, JsonElement parametros)
    {
        var parrafos = documento.Parrafos;
        for (var indice = 0; indice < parrafos.Count; indice++)
        {
            var parrafo = parrafos[indice];
            // El logo de la caratula no es una figura del informe (cambio #57).
            if (documento.EsCaratula(parrafo) || (!parrafo.Descendants<Inline>().Any() && !parrafo.Descendants<Anchor>().Any()))
            {
                continue;
            }

            var anterior = indice > 0 ? TextoParrafo.Normalizar(parrafos[indice - 1]) : string.Empty;
            if (!anterior.StartsWith("figura", StringComparison.Ordinal))
            {
                yield return new HallazgoRegla(
                    documento.Ubicar(parrafo), "La figura no tiene encima su numero y titulo (\"Figura N. ...\").", Severidad.Advertencia, parrafo);
            }
        }

        var numero = 0;
        // Una tabla en la caratula (por ejemplo, para ordenar los datos) tampoco lleva "Tabla N" (cambio #57).
        foreach (var tabla in documento.Cuerpo.Elements<Table>().Where(t => !t.Descendants<Paragraph>().Any(documento.EsCaratula)))
        {
            numero++;
            var anterior = tabla.PreviousSibling<Paragraph>();
            var texto = anterior is null ? string.Empty : TextoParrafo.Normalizar(anterior);
            if (!texto.StartsWith("tabla", StringComparison.Ordinal))
            {
                yield return new HallazgoRegla(
                    $"Tabla {numero}", "La tabla no tiene encima su numero y titulo (\"Tabla N. ...\").", Severidad.Advertencia, tabla);
            }
        }
    }
}
