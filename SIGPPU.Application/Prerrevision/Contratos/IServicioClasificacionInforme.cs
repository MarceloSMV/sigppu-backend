using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision.Contratos;

public record ClasificacionInformeDto(
    string AreaPrincipal, string? AreaSecundaria, string? Justificacion, string Origen, string AreaPrincipalIA, DateTime Fecha,
    string? AreaSugeridaNombre = null, string? AreaSugeridaDescripcion = null);

// Clasificacion del informe en un area de especializacion (innovacion, cambio #29). Solo apoya al presidente
// al elegir docente: la asignacion siempre es suya (RN-07, regla de oro 7).
public interface IServicioClasificacionInforme
{
    // Pide a la IA el area del informe y guarda el resultado (reemplaza al anterior). Falla de IA: ExcepcionServicioNoDisponible.
    Task<ClasificacionInformeDto> ClasificarAsync(VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default);

    Task<ClasificacionInformeDto?> ConsultarAsync(VersionInformeId versionId, CancellationToken cancelacion = default);

    Task<ClasificacionInformeDto> CorregirAsync(
        VersionInformeId versionId, string areaPrincipal, string? areaSecundaria, CancellationToken cancelacion = default);
}
