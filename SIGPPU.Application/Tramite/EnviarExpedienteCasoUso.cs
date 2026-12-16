using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class EnviarExpedienteCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IServicioPrerrevision prerrevision,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, bool confirmaFormato, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerDelEstudianteAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay parametros configurados.");

        var formato = await ConsultarFormatoAsync(expediente, cancelacion);
        expediente.Enviar(parametros.RequisitosObligatorios, formato, confirmaFormato, usuarioActual.Id, reloj.UtcAhora);

        await expedientes.GuardarCambiosAsync(cancelacion);
    }

    private async Task<ResultadoFormatoInforme?> ConsultarFormatoAsync(Expediente expediente, CancellationToken cancelacion)
    {
        if (expediente.Informe is not { } informe)
        {
            return null;
        }

        var resultado = await prerrevision.ConsultarAsync(informe.Id, cancelacion);
        return resultado is null
            ? null
            : new ResultadoFormatoInforme(resultado.FormatoAprobado, resultado.ReglasEvaluables - resultado.ReglasCumplidas);
    }
}
