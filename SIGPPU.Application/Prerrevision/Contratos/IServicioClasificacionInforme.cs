using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision.Contratos;

public record ClasificacionInformeDto(
    string AreaPrincipal, string? AreaSecundaria, string? Justificacion, string Origen, string AreaPrincipalIA, DateTime Fecha,
    string? AreaSugeridaNombre = null, string? AreaSugeridaDescripcion = null);

public interface IServicioClasificacionInforme
{
    Task<ClasificacionInformeDto> ClasificarAsync(VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default);

    Task<ClasificacionInformeDto?> ConsultarAsync(VersionInformeId versionId, CancellationToken cancelacion = default);

    Task<ClasificacionInformeDto> CorregirAsync(
        VersionInformeId versionId, string areaPrincipal, string? areaSecundaria, CancellationToken cancelacion = default);
}
