using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Application.Prerrevision.Contratos;

public record IncumplimientoDto(string Origen, string Ubicacion, string Descripcion, Severidad Severidad);

// Una fila por regla de formato de la guia: cumplida o por levantar, con hasta 5 ejemplos de donde falla.
public record ReglaResultadoDto(
    string Codigo, string Descripcion, bool Evaluable, bool Cumple, Severidad? Severidad, int Ocurrencias, IReadOnlyList<string> Detalle);

// FormatoAprobado: todas las reglas de formato evaluables se cumplen (D-29: condicion para enviar a Secretaria).
// Las sugerencias de la IA son orientativas y no intervienen en la aprobacion.
public record PrerrevisionResumenDto(
    ModalidadPrerrevision Modalidad,
    string? MotivoManual,
    DateTime Fecha,
    bool FormatoAprobado,
    int ReglasCumplidas,
    int ReglasEvaluables,
    IReadOnlyList<ReglaResultadoDto> Reglas,
    IReadOnlyList<IncumplimientoDto> SugerenciasIA);
