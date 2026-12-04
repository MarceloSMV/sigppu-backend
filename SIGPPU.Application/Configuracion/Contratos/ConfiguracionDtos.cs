using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Configuracion.Contratos;

public record ComisionVigenteDto(ComisionId Id, UsuarioId PresidenteId, IReadOnlyList<UsuarioId> DocentesIds);

public record ParametrosTramiteDto(
    int DuracionMinimaMeses,
    int PlazoSubsanacionDiasHabiles,
    int TamanoMaximoMb,
    IReadOnlyList<TipoDocumento> RequisitosObligatorios,
    int CicloMinimo,
    int CreditosMinimos);

public record PuntoEstructuraDto(PuntoEstructuraId Id, string Codigo, string Titulo, int Orden, bool Obligatorio);

public record ItemObservacionDto(ItemObservacionId Id, string Descripcion);

public record ReglaPrerrevisionDto(ReglaPrerrevisionId Id, string Codigo, string Tipo, string ParametrosJson);
