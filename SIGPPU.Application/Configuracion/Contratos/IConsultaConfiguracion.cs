namespace SIGPPU.Application.Configuracion.Contratos;

public interface IConsultaConfiguracion
{
    Task<ComisionVigenteDto?> ObtenerComisionVigenteAsync(CancellationToken cancelacion = default);

    Task<ParametrosTramiteDto?> ObtenerParametrosAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraVigentesAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<ItemObservacionDto>> ObtenerItemsBancoVigentesAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<ReglaPrerrevisionDto>> ObtenerReglasActivasAsync(CancellationToken cancelacion = default);
}
