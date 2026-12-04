using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record RegistrarExpedientePeticion(string EmpresaNombre, string? EmpresaRuc, DateOnly PracticaInicio, DateOnly? PracticaFin);

public record ExpedienteResumenDto(
    Guid Id,
    string EmpresaNombre,
    EstadoExpediente Estado,
    bool EsReiterativo,
    DateTime FechaRegistro,
    DateTime? FechaPresentacion);

public record DocumentoExpedienteDto(Guid Id, TipoDocumento Tipo, string NombreOriginal, long TamanoBytes, DateTime FechaCarga);

public record ExpedienteDetalleDto(
    Guid Id,
    string EmpresaNombre,
    string? EmpresaRuc,
    EstadoExpediente Estado,
    bool EsReiterativo,
    DateTime FechaRegistro,
    DateTime? FechaPresentacion,
    IReadOnlyList<DocumentoExpedienteDto> Documentos,
    int VersionesInforme);
