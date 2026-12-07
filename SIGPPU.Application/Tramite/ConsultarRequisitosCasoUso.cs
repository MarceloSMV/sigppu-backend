using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Comun;

namespace SIGPPU.Application.Tramite;

public class ConsultarRequisitosCasoUso(IConsultaConfiguracion configuracion)
{
    public async Task<RequisitosTramiteDto> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay parametros configurados.");

        return new RequisitosTramiteDto(
            parametros.RequisitosObligatorios,
            parametros.DuracionMinimaMeses,
            parametros.HorasMinimas,
            parametros.TamanoMaximoMb);
    }
}
