using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Infrastructure.Comun.Word;
using SIGPPU.Infrastructure.Prerrevision.Reglas;

namespace SIGPPU.Infrastructure.Prerrevision;

// Reusa las mismas estrategias de la prerrevision: lo que una regla detecta se convierte en un comentario de Word
// en el parrafo exacto. Los problemas sin lugar concreto (margenes, apartados faltantes) y las sugerencias de la IA
// se comentan en el primer titulo del informe.
public class AnotadorInformeOpenXml(IEnumerable<IEstrategiaRegla> estrategias) : IAnotadorInforme
{
    private const string Autor = "SIGPPU - Prerrevision";
    private const string Iniciales = "SIG";

    private readonly Dictionary<string, IEstrategiaRegla> _estrategias = estrategias.ToDictionary(e => e.Tipo, StringComparer.OrdinalIgnoreCase);

    public byte[] Anotar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas, IReadOnlyList<HallazgoIADto> sugerenciasIA)
    {
        using var copia = new MemoryStream();
        contenidoDocx.CopyTo(copia);

        using (var documento = WordprocessingDocument.Open(copia, true))
        {
            var principal = documento.MainDocumentPart!;
            var cuerpo = EvaluadorReglasDeterministaOpenXml.ObtenerCuerpo(documento);
            var evaluado = new DocumentoEvaluado(cuerpo);
            var general = ParrafoGeneral(evaluado);

            var notas = new Dictionary<Paragraph, List<string>>();
            void Anotar(Paragraph parrafo, string texto)
            {
                if (!notas.TryGetValue(parrafo, out var lista))
                {
                    notas[parrafo] = lista = [];
                }

                if (!lista.Contains(texto))
                {
                    lista.Add(texto);
                }
            }

            foreach (var regla in reglas)
            {
                if (!_estrategias.TryGetValue(regla.Tipo, out var estrategia))
                {
                    continue;
                }

                foreach (var hallazgo in estrategia.Evaluar(evaluado, regla))
                {
                    Anotar(Destino(hallazgo.Elemento, general), $"[{regla.Codigo}] {hallazgo.Descripcion}");
                }
            }

            var comentarios = ComentariosWord.Obtener(principal);
            var siguienteId = ComentariosWord.SiguienteId(comentarios);

            foreach (var (parrafo, lineas) in notas)
            {
                ComentariosWord.Comentar(comentarios, parrafo, siguienteId++, Autor, Iniciales, lineas);
            }

            if (sugerenciasIA.Count > 0)
            {
                ComentariosWord.Comentar(comentarios, general, siguienteId, Autor, Iniciales,
                    ["Sugerencias de contenido de la IA (orientativas, no bloquean el envio):",
                     .. sugerenciasIA.Select(s => $"- {s.Ubicacion}: {s.Descripcion}")]);
            }

            comentarios.Save();
            principal.Document.Save();
        }

        return copia.ToArray();
    }

    private static Paragraph ParrafoGeneral(DocumentoEvaluado documento) =>
        documento.Parrafos.FirstOrDefault(p =>
            p.ParagraphProperties?.ParagraphStyleId?.Val?.Value?.StartsWith("Heading1", StringComparison.OrdinalIgnoreCase) ?? false)
        ?? documento.Parrafos.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.InnerText))
        ?? documento.Cuerpo.AppendChild(new Paragraph());

    private static Paragraph Destino(OpenXmlElement? elemento, Paragraph general) => elemento switch
    {
        Paragraph parrafo => parrafo,
        Table tabla => tabla.PreviousSibling<Paragraph>() ?? tabla.Descendants<Paragraph>().FirstOrDefault() ?? general,
        Run fragmento => fragmento.Ancestors<Paragraph>().FirstOrDefault() ?? general,
        _ => general,
    };
}
