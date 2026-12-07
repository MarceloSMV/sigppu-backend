using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Application.Prerrevision.Puertos;

// Evaluable = existe una estrategia para el tipo de la regla; si no, la regla se informa como "no evaluable".
public record ReglaEvaluadaDto(ReglaPrerrevisionDto Regla, string Descripcion, bool Evaluable, IReadOnlyList<Incumplimiento> Incumplimientos);

public interface IEvaluadorReglasDeterministas
{
    IReadOnlyList<ReglaEvaluadaDto> Evaluar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas);

    IReadOnlyList<ReglaEvaluadaDto> Describir(IReadOnlyList<ReglaPrerrevisionDto> reglas);
}
