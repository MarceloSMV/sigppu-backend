using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record RequisitosTramiteDto(
    IReadOnlyList<TipoDocumento> Documentos,
    int DuracionMinimaMeses,
    int HorasMinimas,
    int TamanoMaximoMb);

public record ExpedienteResumenDto(
    Guid Id,
    EstadoExpediente Estado,
    bool EsReiterativo,
    DateTime FechaRegistro,
    DateTime? FechaPresentacion,
    string? EstudianteCodigo = null,
    string? EstudianteNombre = null,
    bool DevolucionPorNotificar = false);

public record DocumentoExpedienteDto(Guid Id, TipoDocumento Tipo, string NombreOriginal, long TamanoBytes, DateTime FechaCarga);

public record ExpedienteDetalleDto(
    Guid Id,
    EstadoExpediente Estado,
    bool EsReiterativo,
    DateTime FechaRegistro,
    DateTime? FechaPresentacion,
    IReadOnlyList<DocumentoExpedienteDto> Documentos,
    int EntregaInforme,
    string? EstudianteCodigo,
    string? EstudianteNombre,
    bool DevolucionPorNotificar = false,
    Guid? DocenteEvaluadorId = null,
    string? DocenteEvaluadorNombre = null,
    string? MemorandumNombre = null,
    long? MemorandumTamanoBytes = null);
