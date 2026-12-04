using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Comun;

namespace SIGPPU.Application.Tramite;

public class ConsultarRequisitosCasoUso(IConsultaConfiguracion configuracion)
{
    public async Task<IReadOnlyList<TipoDocumento>> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion);
        return parametros?.RequisitosObligatorios ?? [];
    }
}
