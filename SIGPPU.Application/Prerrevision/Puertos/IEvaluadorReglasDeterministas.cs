using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Application.Prerrevision.Puertos;

public interface IEvaluadorReglasDeterministas
{
    IReadOnlyList<Incumplimiento> Evaluar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas);
}
