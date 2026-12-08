using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Configuracion.Contratos;

public record ComisionVigenteDto(ComisionId Id, UsuarioId PresidenteId, IReadOnlyList<UsuarioId> DocentesIds);

public record ParametrosTramiteDto(
    int DuracionMinimaMeses,
    int TamanoMaximoMb,
    IReadOnlyList<TipoDocumento> RequisitosObligatorios,
    int CicloMinimo,
    int CreditosMinimos,
    int HorasMinimas);

public record PuntoEstructuraDto(
    PuntoEstructuraId Id, string Codigo, string Titulo, int Orden, bool Obligatorio, RevisionIAPunto RevisionIA = RevisionIAPunto.Seccion);


public record AreaEspecializacionDto(string Codigo, string Nombre, string Descripcion);

public record AreasDocenteDto(UsuarioId DocenteId, IReadOnlyList<string> Areas);

public record ReglaPrerrevisionDto(ReglaPrerrevisionId Id, string Codigo, string Tipo, string ParametrosJson);
