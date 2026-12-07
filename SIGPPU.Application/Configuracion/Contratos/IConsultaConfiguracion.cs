namespace SIGPPU.Application.Configuracion.Contratos;

public interface IConsultaConfiguracion
{
    Task<ComisionVigenteDto?> ObtenerComisionVigenteAsync(CancellationToken cancelacion = default);

    Task<ParametrosTramiteDto?> ObtenerParametrosAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraVigentesAsync(CancellationToken cancelacion = default);


    Task<IReadOnlyList<ReglaPrerrevisionDto>> ObtenerReglasActivasAsync(CancellationToken cancelacion = default);

    // Catalogo de areas de especializacion activas, en su orden de presentacion.
    Task<IReadOnlyList<AreaEspecializacionDto>> ObtenerAreasEspecializacionAsync(CancellationToken cancelacion = default);

    // Areas declaradas por cada docente (solo los que tienen perfil).
    Task<IReadOnlyList<AreasDocenteDto>> ObtenerAreasDocentesAsync(CancellationToken cancelacion = default);
}
