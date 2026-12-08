using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion;

public class ConsultaConfiguracionServicio(
    IComisionRepositorio comisiones,
    IParametrosTramiteRepositorio parametros,
    IGuiaRepositorio guias,
    IAreaEspecializacionRepositorio areas,
    IPerfilDocenteRepositorio perfiles) : IConsultaConfiguracion
{
    public async Task<IReadOnlyList<AreaEspecializacionDto>> ObtenerAreasEspecializacionAsync(CancellationToken cancelacion = default) =>
        (await areas.ListarActivasAsync(cancelacion))
            .OrderBy(a => a.EsOtro).ThenBy(a => a.Orden)
            .Select(a => new AreaEspecializacionDto(a.Codigo, a.Nombre, a.Descripcion))
            .ToList();

    public async Task<IReadOnlyList<AreasDocenteDto>> ObtenerAreasDocentesAsync(CancellationToken cancelacion = default) =>
        (await perfiles.ListarAsync(cancelacion))
            .Select(p => new AreasDocenteDto(p.DocenteId, p.Areas))
            .ToList();

    public async Task<ComisionVigenteDto?> ObtenerComisionVigenteAsync(CancellationToken cancelacion = default)
    {
        var comision = await comisiones.BuscarVigenteAsync(cancelacion);
        if (comision is null)
        {
            return null;
        }

        var docentesIds = comision.Integrantes.Where(i => !i.EsPresidente).Select(i => i.UsuarioId).ToList();
        return new ComisionVigenteDto(comision.Id, comision.ObtenerPresidenteId(), docentesIds);
    }

    public async Task<ParametrosTramiteDto?> ObtenerParametrosAsync(CancellationToken cancelacion = default)
    {
        var parametrosTramite = await parametros.BuscarUnicoAsync(cancelacion);
        if (parametrosTramite is null)
        {
            return null;
        }

        return new ParametrosTramiteDto(
            parametrosTramite.DuracionMinimaMeses,
            parametrosTramite.TamanoMaximoMb,
            parametrosTramite.RequisitosObligatorios,
            parametrosTramite.CicloMinimo,
            parametrosTramite.CreditosMinimos,
            parametrosTramite.HorasMinimas);
    }

    public async Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraTodasLasGuiasAsync(CancellationToken cancelacion = default) =>
        (await guias.ListarAsync(cancelacion)).SelectMany(g => g.Puntos).Select(ADto).ToList();

    private static PuntoEstructuraDto ADto(PuntoEstructura p) => new(p.Id, p.Codigo, p.Titulo, p.Orden, p.Obligatorio, p.RevisionIA);

    public async Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraVigentesAsync(CancellationToken cancelacion = default)
    {
        var guia = await guias.BuscarVigenteAsync(cancelacion);
        if (guia is null)
        {
            return [];
        }

        return guia.Puntos
            .OrderBy(p => p.Orden)
            .Select(ADto)
            .ToList();
    }

    public async Task<IReadOnlyList<ReglaPrerrevisionDto>> ObtenerReglasActivasAsync(CancellationToken cancelacion = default)
    {
        var guia = await guias.BuscarVigenteAsync(cancelacion);
        if (guia is null)
        {
            return [];
        }

        return guia.Reglas
            .Where(r => r.Activa)
            .Select(r => new ReglaPrerrevisionDto(r.Id, r.Codigo, r.Tipo, r.ParametrosJson))
            .ToList();
    }
}
