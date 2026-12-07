using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SIGPPU.Infrastructure.Comun.Word;

// Comentarios de Word (los globos del margen) sobre un parrafo. Lo usan la prerrevision (errores de formato) y el
// tramite (observaciones de la comision).
internal static class ComentariosWord
{
    public static Comments Obtener(MainDocumentPart principal)
    {
        var parte = principal.WordprocessingCommentsPart ?? principal.AddNewPart<WordprocessingCommentsPart>();
        parte.Comments ??= new Comments();
        return parte.Comments;
    }

    public static int SiguienteId(Comments comentarios) =>
        comentarios.Elements<Comment>()
            .Select(c => int.TryParse(c.Id?.Value, out var id) ? id : 0)
            .DefaultIfEmpty(0).Max() + 1;

    public static void Comentar(
        Comments comentarios, Paragraph parrafo, int id, string autor, string iniciales, IEnumerable<string> lineas)
    {
        var identificador = id.ToString();
        var comentario = new Comment { Id = identificador, Author = autor, Initials = iniciales, Date = DateTime.UtcNow };
        foreach (var linea in lineas)
        {
            comentario.AppendChild(new Paragraph(new Run(new Text(linea) { Space = SpaceProcessingModeValues.Preserve })));
        }

        comentarios.AppendChild(comentario);

        var inicio = new CommentRangeStart { Id = identificador };
        if (parrafo.ParagraphProperties is { } propiedades)
        {
            propiedades.InsertAfterSelf(inicio);
        }
        else
        {
            parrafo.PrependChild(inicio);
        }

        parrafo.AppendChild(new CommentRangeEnd { Id = identificador });
        parrafo.AppendChild(new Run(new CommentReference { Id = identificador }));
    }
}
