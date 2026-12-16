using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Application.Prerrevision.Puertos;

public record ReglaEvaluadaDto(ReglaPrerrevisionDto Regla, string Descripcion, bool Evaluable, IReadOnlyList<Incumplimiento> Incumplimientos);

public interface IEvaluadorReglasDeterministas
{
    IReadOnlyList<ReglaEvaluadaDto> Evaluar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas);

    IReadOnlyList<ReglaEvaluadaDto> Describir(IReadOnlyList<ReglaPrerrevisionDto> reglas);
}
