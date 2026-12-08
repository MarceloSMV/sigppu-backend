using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Infrastructure.Comun.Word;

namespace SIGPPU.Infrastructure.Prerrevision.Reglas;

// Patron Strategy: cada tipo de regla de la guia (ReglaPrerrevision.Tipo) tiene su estrategia. Las estrategias se
// descubren y registran solas por inyeccion de dependencias (ver DependencyInjection), asi que una regla nueva es
// solo una clase nueva; sus valores (fuente, tamano, secciones...) viven en ParametrosJson, editables sin redeploy.
public interface IEstrategiaRegla
{
    string Tipo { get; }

    string Describir(ReglaPrerrevisionDto regla);

    IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, ReglaPrerrevisionDto regla);
}

// Elemento: el parrafo, fragmento o tabla del .docx donde esta el problema (null = todo el documento).
// Lo usa el anotador para poner el comentario de Word en el lugar exacto.
public sealed record HallazgoRegla(string Ubicacion, string Descripcion, Severidad Severidad, OpenXmlElement? Elemento);

public sealed class DocumentoEvaluado(Body cuerpo)
{
    private readonly Dictionary<Paragraph, int> _indice = cuerpo.Elements<Paragraph>()
        .Select((parrafo, posicion) => (parrafo, posicion))
        .ToDictionary(x => x.parrafo, x => x.posicion);

    public Body Cuerpo { get; } = cuerpo;

    public IReadOnlyList<Paragraph> Parrafos { get; } = cuerpo.Elements<Paragraph>().ToList();

    // Caratula (cambio #57): todo lo anterior al primer titulo de nivel 1, tambien lo que esta en tablas. Tiene su
    // propio formato (regla Caratula), por eso las reglas del cuerpo (tamano, justificado, interlineado) no la revisan.
    // Si el informe no tiene titulos de nivel 1 no se reconoce caratula.
    public IReadOnlyList<Paragraph> Caratula => _caratula ??= CalcularCaratula();

    private IReadOnlyList<Paragraph>? _caratula;
    private HashSet<Paragraph>? _enCaratula;

    public bool EsCaratula(Paragraph parrafo) => (_enCaratula ??= [.. Caratula]).Contains(parrafo);

    private List<Paragraph> CalcularCaratula()
    {
        var inicio = Comun.Word.EstilosWord.InicioDespuesDeCaratula(Parrafos);
        if (inicio <= 0)
        {
            return [];
        }

        var fin = Parrafos[inicio];
        return Cuerpo.Descendants<Paragraph>().TakeWhile(p => p != fin).ToList();
    }

    public string Ubicar(Paragraph parrafo)
    {
        if (!_indice.TryGetValue(parrafo, out var posicion))
        {
            return "Tabla";
        }

        var texto = parrafo.InnerText.Trim();
        var extracto = texto.Length > 40 ? texto[..40] + "..." : texto;
        return extracto.Length == 0 ? $"Parrafo {posicion + 1}" : $"Parrafo {posicion + 1} (\"{extracto}\")";
    }
}

// Patron Template Method: el esqueleto (leer los parametros de la regla y evaluar) es comun; cada regla concreta
// solo implementa los pasos que cambian.
internal abstract class ReglaBase : IEstrategiaRegla
{
    private static readonly JsonElement SinParametros = JsonDocument.Parse("{}").RootElement;

    public abstract string Tipo { get; }

    public string Describir(ReglaPrerrevisionDto regla) => Describir(LeerParametros(regla));

    public IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, ReglaPrerrevisionDto regla) =>
        Evaluar(documento, LeerParametros(regla));

    protected abstract string Describir(JsonElement parametros);

    protected abstract IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, JsonElement parametros);

    protected static string Texto(JsonElement parametros, string nombre, string predeterminado) =>
        parametros.TryGetProperty(nombre, out var valor) && valor.ValueKind == JsonValueKind.String ? valor.GetString()! : predeterminado;

    protected static decimal Numero(JsonElement parametros, string nombre, decimal predeterminado) =>
        parametros.TryGetProperty(nombre, out var valor) && valor.ValueKind == JsonValueKind.Number ? valor.GetDecimal() : predeterminado;

    protected static IReadOnlyList<string> Lista(JsonElement parametros, string nombre) =>
        parametros.TryGetProperty(nombre, out var valor) && valor.ValueKind == JsonValueKind.Array
            ? valor.EnumerateArray().Select(e => e.GetString() ?? string.Empty).Where(e => e.Length > 0).ToList()
            : [];

    private static JsonElement LeerParametros(ReglaPrerrevisionDto regla) =>
        string.IsNullOrWhiteSpace(regla.ParametrosJson) ? SinParametros : JsonDocument.Parse(regla.ParametrosJson).RootElement;
}

// Template Method para reglas que revisan el formato de cada fragmento de texto (fuente, tamano, color).
// Agrupa por parrafo: un hallazgo por parrafo afectado, no uno por fragmento.
internal abstract class ReglaPorFragmento : ReglaBase
{
    protected abstract Severidad Severidad { get; }

    // Fuente y color se exigen tambien en la caratula; el tamano no (su titulo va mas grande, cambio #57).
    protected virtual bool RevisaCaratula => true;

    protected abstract string? Verificar(RunProperties? propiedades, JsonElement parametros);

    protected sealed override IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, JsonElement parametros)
    {
        foreach (var parrafo in documento.Cuerpo.Descendants<Paragraph>().Where(p => RevisaCaratula || !documento.EsCaratula(p)))
        {
            var problema = parrafo.Descendants<Run>()
                .Where(fragmento => !string.IsNullOrWhiteSpace(fragmento.InnerText))
                .Select(fragmento => Verificar(fragmento.RunProperties, parametros))
                .FirstOrDefault(mensaje => mensaje is not null);

            if (problema is not null)
            {
                yield return new HallazgoRegla(documento.Ubicar(parrafo), problema, Severidad, parrafo);
            }
        }
    }
}

// Template Method para reglas que revisan propiedades de cada parrafo con texto (interlineado, alineacion).
internal abstract class ReglaPorParrafo : ReglaBase
{
    protected abstract Severidad Severidad { get; }

    protected abstract string? Verificar(Paragraph parrafo, JsonElement parametros);

    protected sealed override IEnumerable<HallazgoRegla> Evaluar(DocumentoEvaluado documento, JsonElement parametros)
    {
        // La caratula tiene su propio formato (regla Caratula, cambio #57): no se le exige justificado ni interlineado.
        foreach (var parrafo in documento.Parrafos.Where(p => !string.IsNullOrWhiteSpace(p.InnerText) && !documento.EsCaratula(p)))
        {
            var problema = Verificar(parrafo, parametros);
            if (problema is not null)
            {
                yield return new HallazgoRegla(documento.Ubicar(parrafo), problema, Severidad, parrafo);
            }
        }
    }
}

internal static partial class TextoParrafo
{
    public static string Normalizar(Paragraph parrafo) => Quitar(parrafo.InnerText.Trim());

    public static string Quitar(string texto) => texto
        .Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u")
        .Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U")
        .ToLowerInvariant();

    // "capitulo i" no debe coincidir con "capitulo ii", ni "1.1" con "1.10": despues de la palabra no puede seguir
    // otra letra o digito.
    public static bool EmpiezaCon(string textoNormalizado, string palabra)
    {
        var buscada = Quitar(palabra);
        if (!textoNormalizado.StartsWith(buscada, StringComparison.Ordinal))
        {
            return false;
        }

        return textoNormalizado.Length == buscada.Length || !char.IsLetterOrDigit(textoNormalizado[buscada.Length]);
    }

    // Quita la numeracion inicial de un titulo ya normalizado: "1.2. alcance" -> "alcance", "2.1 descripcion" ->
    // "descripcion" (cambio #56). Si no hay numeracion devuelve el mismo texto.
    public static string SinNumeracion(string textoNormalizado) => Numeracion().Replace(textoNormalizado, string.Empty, 1);

    // Nivel del titulo (Heading1 = 1, Heading2 = 2...), o null si el parrafo no es un titulo.
    // Por nombre de estilo o nivel de esquema, sin importar el idioma de Word (cambio #57).
    public static int? NivelTitulo(Paragraph parrafo) => Comun.Word.EstilosWord.NivelTitulo(parrafo);

    [System.Text.RegularExpressions.GeneratedRegex(@"^\d+(\.\d+)*\.?\s+")]
    private static partial System.Text.RegularExpressions.Regex Numeracion();

    public static bool EsTitulo(Paragraph parrafo) => Comun.Word.EstilosWord.EsTitulo(parrafo);
}
