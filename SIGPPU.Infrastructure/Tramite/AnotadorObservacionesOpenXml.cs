using System.Globalization;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Infrastructure.Comun.Word;

namespace SIGPPU.Infrastructure.Tramite;

// Pone cada observacion de la comision como comentario de Word en el titulo de su seccion (cambio #41). Busca desde
// el primer titulo de nivel 1, para no caer en la caratula, y prefiere los parrafos con estilo de titulo, para no caer
// en la linea del indice. Si la seccion no aparece, la observacion va al primer titulo con una aclaracion.
public class AnotadorObservacionesOpenXml : IAnotadorObservaciones
{
    private const string Autor = "SIGPPU - Comisión evaluadora";
    private const string Iniciales = "CE";

    public byte[] Anotar(Stream contenidoDocx, string encabezadoGeneral, IReadOnlyList<ObservacionEnInforme> observaciones)
    {
        using var copia = new MemoryStream();
        contenidoDocx.CopyTo(copia);

        using (var documento = WordprocessingDocument.Open(copia, true))
        {
            var principal = documento.MainDocumentPart ?? throw new InvalidOperationException("El documento .docx no tiene cuerpo.");
            var cuerpo = principal.Document.Body ?? throw new InvalidOperationException("El documento .docx no tiene cuerpo.");

            var parrafos = cuerpo.Elements<Paragraph>().ToList();
            var inicio = Math.Max(0, EstilosWord.InicioDespuesDeCaratula(parrafos));
            var candidatos = parrafos.Skip(inicio).ToList();
            var general = candidatos.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.InnerText)) ?? cuerpo.AppendChild(new Paragraph());

            // La caratula es lo que esta antes del primer titulo de nivel 1: su primer parrafo con texto.
            var caratula = parrafos.Take(inicio).FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.InnerText)) ?? general;

            var notas = new List<(Paragraph Parrafo, List<string> Lineas)> { (general, [encabezadoGeneral]) };
            foreach (var observacion in observaciones)
            {
                var destino = observacion.Ubicacion switch
                {
                    UbicacionObservacion.General => general,
                    UbicacionObservacion.Caratula => caratula,
                    _ => Buscar(candidatos, observacion.Encabezados),
                };
                var lineas = destino is null
                    ? [$"(No se encontró en el informe la sección \"{observacion.Punto}\".)", .. observacion.Lineas]
                    : observacion.Lineas.ToList();
                var parrafo = destino ?? general;

                var existente = notas.FindIndex(n => n.Parrafo == parrafo);
                if (existente >= 0)
                {
                    notas[existente].Lineas.AddRange(lineas);
                }
                else
                {
                    notas.Add((parrafo, lineas));
                }
            }

            var comentarios = ComentariosWord.Obtener(principal);
            var siguienteId = ComentariosWord.SiguienteId(comentarios);
            foreach (var (parrafo, lineas) in notas)
            {
                ComentariosWord.Comentar(comentarios, parrafo, siguienteId++, Autor, Iniciales, lineas);
            }

            comentarios.Save();
            principal.Document.Save();
        }

        return copia.ToArray();
    }

    private static Paragraph? Buscar(IReadOnlyList<Paragraph> parrafos, IReadOnlyList<string> encabezados)
    {
        var buscados = encabezados.Select(Normalizar).Where(e => e.Length > 0).ToList();
        // Se compara con y sin la numeracion del titulo: "2.1" coincide con "2.1 Descripcion..." y "Alcance y
        // limitaciones" con "1.2. Alcance y limitaciones" (cambio #56).
        static bool Empieza(string texto, string buscado) => texto.StartsWith(buscado, StringComparison.Ordinal)
            && (texto.Length == buscado.Length || !char.IsLetterOrDigit(texto[buscado.Length]));
        bool Coincide(Paragraph parrafo)
        {
            var texto = Normalizar(parrafo.InnerText);
            var sinNumeracion = Prerrevision.Reglas.TextoParrafo.SinNumeracion(texto);
            return buscados.Any(b => Empieza(texto, b) || Empieza(sinNumeracion, b));
        }

        return parrafos.FirstOrDefault(p => EstilosWord.EsTitulo(p) && Coincide(p))
            ?? parrafos.FirstOrDefault(Coincide);
    }

    private static string Normalizar(string texto)
    {
        var descompuesto = texto.Trim().Normalize(NormalizationForm.FormD);
        var sinTildes = new StringBuilder(descompuesto.Length);
        foreach (var caracter in descompuesto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark)
            {
                sinTildes.Append(caracter);
            }
        }

        return sinTildes.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
    }
}
