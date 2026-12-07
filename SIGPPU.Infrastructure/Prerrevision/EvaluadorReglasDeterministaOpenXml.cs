using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Infrastructure.Prerrevision.Reglas;

namespace SIGPPU.Infrastructure.Prerrevision;

// Contexto del patron Strategy: recibe todas las estrategias registradas y elige la que corresponde al tipo de cada regla.
public class EvaluadorReglasDeterministaOpenXml(IEnumerable<IEstrategiaRegla> estrategias) : IEvaluadorReglasDeterministas
{
    private readonly Dictionary<string, IEstrategiaRegla> _estrategias = estrategias.ToDictionary(e => e.Tipo, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<ReglaEvaluadaDto> Evaluar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas)
    {
        using var documento = WordprocessingDocument.Open(contenidoDocx, false);
        var evaluado = new DocumentoEvaluado(ObtenerCuerpo(documento));

        return reglas.Select(regla =>
        {
            if (!_estrategias.TryGetValue(regla.Tipo, out var estrategia))
            {
                return NoEvaluable(regla);
            }

            var incumplimientos = estrategia.Evaluar(evaluado, regla)
                .Select(h => Incumplimiento.DeRegla(regla.Id, Recortar(h.Ubicacion), h.Descripcion, h.Severidad))
                .ToList();
            return new ReglaEvaluadaDto(regla, estrategia.Describir(regla), true, incumplimientos);
        }).ToList();
    }

    public IReadOnlyList<ReglaEvaluadaDto> Describir(IReadOnlyList<ReglaPrerrevisionDto> reglas) =>
        reglas.Select(regla => _estrategias.TryGetValue(regla.Tipo, out var estrategia)
            ? new ReglaEvaluadaDto(regla, estrategia.Describir(regla), true, [])
            : NoEvaluable(regla)).ToList();

    internal static Body ObtenerCuerpo(WordprocessingDocument documento) =>
        documento.MainDocumentPart?.Document.Body ?? throw new InvalidOperationException("El documento .docx no tiene cuerpo.");

    private static ReglaEvaluadaDto NoEvaluable(ReglaPrerrevisionDto regla) =>
        new(regla, $"Tipo de regla \"{regla.Tipo}\" sin verificador automatico", false, []);

    private static string Recortar(string ubicacion) => ubicacion.Length <= 200 ? ubicacion : ubicacion[..197] + "...";
}
