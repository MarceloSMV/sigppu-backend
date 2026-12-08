using System.Text.Json;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Infrastructure.Comun.Word;

namespace SIGPPU.Infrastructure.Prerrevision.Reglas;

// Cambio #57: formato de la caratula segun la guia. Arriba, el logo de la universidad centrado; el texto (universidad,
// facultad, escuela, titulo del informe, lugar y anio) centrado; y los datos ("Estudiante: ...", "Codigo: ...") a la
// izquierda. La caratula es lo anterior al primer titulo de nivel 1. Parametros: {"logo": true, "datosIzquierda": true}.
internal sealed partial class ReglaCaratula : ReglaBase
{
    public override string Tipo => "Caratula";

    protected override string Describir(JsonElement parametros) =>
        "Carátula: logo de la universidad centrado arriba, texto centrado y datos a la izquierda";

    protected override IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, JsonElement parametros)
    {
        var caratula = documento.Caratula
            .Where(p => !string.IsNullOrWhiteSpace(p.InnerText) || EstilosWord.TieneImagen(p))
            .ToList();
        if (caratula.Count == 0)
        {
            yield return new HallazgoRegla(
                "Inicio del documento",
                "No se encontró la carátula: debe ir antes del primer título (Introducción o Índice), con estilo de título 1.",
                Severidad.Error, null);
            yield break;
        }

        if (Booleano(parametros, "logo"))
        {
            var logo = caratula.FirstOrDefault(EstilosWord.TieneImagen);
            if (logo is null)
            {
                yield return new HallazgoRegla(documento.Ubicar(caratula[0]),
                    "Falta el logo de la universidad al inicio de la carátula.", Severidad.Error, caratula[0]);
            }
            else if (logo != caratula[0])
            {
                yield return new HallazgoRegla(documento.Ubicar(logo),
                    "El logo de la universidad debe ir arriba, antes del texto de la carátula.", Severidad.Advertencia, logo);
            }
            else if (!EstilosWord.EsCentrado(logo))
            {
                yield return new HallazgoRegla(documento.Ubicar(logo),
                    "El logo de la universidad debe estar centrado.", Severidad.Advertencia, logo);
            }
        }

        var datosIzquierda = Booleano(parametros, "datosIzquierda");
        foreach (var parrafo in caratula.Where(p => !string.IsNullOrWhiteSpace(p.InnerText)))
        {
            if (EsDato(parrafo.InnerText))
            {
                if (datosIzquierda && !EstilosWord.EsIzquierda(parrafo))
                {
                    yield return new HallazgoRegla(documento.Ubicar(parrafo),
                        "Los datos de la carátula (estudiante, código, empresa...) van alineados a la izquierda.",
                        Severidad.Advertencia, parrafo);
                }
            }
            else if (!EstilosWord.EsCentrado(parrafo))
            {
                yield return new HallazgoRegla(documento.Ubicar(parrafo),
                    "El texto de la carátula va centrado.", Severidad.Advertencia, parrafo);
            }
        }
    }

    // Un dato es una linea "Etiqueta: valor" (Estudiante: ..., Código: ..., Asesor: ...).
    private static bool EsDato(string texto) => Dato().IsMatch(texto.Trim());

    private static bool Booleano(JsonElement parametros, string nombre) =>
        !parametros.TryGetProperty(nombre, out var valor) || valor.ValueKind != JsonValueKind.False;

    [GeneratedRegex(@"^[^:]{2,40}:\s*\S")]
    private static partial Regex Dato();
}
