using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;

namespace SIGPPU.Application.Prerrevision.Puertos;

// Devuelve una copia del informe con un comentario de Word en cada lugar que incumple la guia. El original no cambia.
public interface IAnotadorInforme
{
    byte[] Anotar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas, IReadOnlyList<HallazgoIADto> sugerenciasIA);
}
