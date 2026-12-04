using SIGPPU.Domain.Prerrevision;

namespace SIGPPU.Application.Prerrevision.Contratos;

public record IncumplimientoDto(string Origen, string Ubicacion, string Descripcion, Severidad Severidad);

public record PrerrevisionResumenDto(
    ModalidadPrerrevision Modalidad, string? MotivoManual, IReadOnlyList<IncumplimientoDto> Incumplimientos);
