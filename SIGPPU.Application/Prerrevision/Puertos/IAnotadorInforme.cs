using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;

namespace SIGPPU.Application.Prerrevision.Puertos;

public interface IAnotadorInforme
{
    byte[] Anotar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas, IReadOnlyList<HallazgoIADto> sugerenciasIA);
}
