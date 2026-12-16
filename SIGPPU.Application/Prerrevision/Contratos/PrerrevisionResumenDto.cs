using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Application.Prerrevision.Contratos;

public record IncumplimientoDto(string Origen, string Ubicacion, string Descripcion, Severidad Severidad);

public record ReglaResultadoDto(
    string Codigo, string Descripcion, bool Evaluable, bool Cumple, Severidad? Severidad, int Ocurrencias, IReadOnlyList<string> Detalle);

public record PrerrevisionResumenDto(
    ModalidadPrerrevision Modalidad,
    string? MotivoManual,
    DateTime Fecha,
    bool FormatoAprobado,
    int ReglasCumplidas,
    int ReglasEvaluables,
    IReadOnlyList<ReglaResultadoDto> Reglas,
    IReadOnlyList<IncumplimientoDto> SugerenciasIA);
