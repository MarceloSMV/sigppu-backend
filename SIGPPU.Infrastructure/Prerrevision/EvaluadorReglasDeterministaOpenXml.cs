using DocumentFormat.OpenXml.Packaging;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Infrastructure.Prerrevision.Reglas;

namespace SIGPPU.Infrastructure.Prerrevision;

public class EvaluadorReglasDeterministaOpenXml : IEvaluadorReglasDeterministas
{
    private static readonly IEstrategiaRegla[] Estrategias =
    [
        new ReglaFuente(),
        new ReglaTamanoFuente(),
        new ReglaInterlineado(),
        new ReglaAlineacion(),
        new ReglaColorFuente(),
        new ReglaMargenes(),
        new ReglaSeccionObligatoria(),
        new ReglaOrdenSecciones(),
        new ReglaTituloFigurasArriba(),
    ];

    public IReadOnlyList<Incumplimiento> Evaluar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas)
    {
        using var documento = WordprocessingDocument.Open(contenidoDocx, false);
        var cuerpo = documento.MainDocumentPart?.Document.Body
            ?? throw new InvalidOperationException("El documento .docx no tiene cuerpo.");

        var incumplimientos = new List<Incumplimiento>();
        foreach (var regla in reglas)
        {
            var estrategia = Estrategias.FirstOrDefault(e => e.Tipo == regla.Tipo);
            if (estrategia is null)
            {
                continue;
            }

            incumplimientos.AddRange(estrategia.Evaluar(cuerpo, regla));
        }

        return incumplimientos;
    }
}
