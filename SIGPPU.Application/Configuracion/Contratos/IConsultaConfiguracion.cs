namespace SIGPPU.Application.Configuracion.Contratos;

public interface IConsultaConfiguracion
{
    Task<ComisionVigenteDto?> ObtenerComisionVigenteAsync(CancellationToken cancelacion = default);

    Task<ParametrosTramiteDto?> ObtenerParametrosAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraVigentesAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraTodasLasGuiasAsync(CancellationToken cancelacion = default);


    Task<IReadOnlyList<ReglaPrerrevisionDto>> ObtenerReglasActivasAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<AreaEspecializacionDto>> ObtenerAreasEspecializacionAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<AreasDocenteDto>> ObtenerAreasDocentesAsync(CancellationToken cancelacion = default);
}
