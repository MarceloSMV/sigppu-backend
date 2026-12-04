using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Configuracion.Puertos;

namespace SIGPPU.Application.Configuracion;

public class ConsultaConfiguracionServicio(
    IComisionRepositorio comisiones,
    IParametrosTramiteRepositorio parametros,
    IGuiaRepositorio guias,
    IBancoObservacionesRepositorio bancos) : IConsultaConfiguracion
{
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
            parametrosTramite.PlazoSubsanacionDiasHabiles,
            parametrosTramite.TamanoMaximoMb,
            parametrosTramite.RequisitosObligatorios,
            parametrosTramite.CicloMinimo,
            parametrosTramite.CreditosMinimos);
    }

    public async Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraVigentesAsync(CancellationToken cancelacion = default)
    {
        var guia = await guias.BuscarVigenteAsync(cancelacion);
        if (guia is null)
        {
            return [];
        }

        return guia.Puntos
            .OrderBy(p => p.Orden)
            .Select(p => new PuntoEstructuraDto(p.Id, p.Codigo, p.Titulo, p.Orden, p.Obligatorio))
            .ToList();
    }

    public async Task<IReadOnlyList<ItemObservacionDto>> ObtenerItemsBancoVigentesAsync(CancellationToken cancelacion = default)
    {
        var banco = await bancos.BuscarVigenteAsync(cancelacion);
        if (banco is null)
        {
            return [];
        }

        return banco.Items
            .Where(i => i.Activo)
            .Select(i => new ItemObservacionDto(i.Id, i.Descripcion))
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
