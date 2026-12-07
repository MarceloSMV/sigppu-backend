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
    public async Task EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await AdjuntarDocumentoCasoUso.ObtenerExpedientePropioAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay parametros configurados.");

        var formato = await ConsultarFormatoAsync(expediente, cancelacion);
        expediente.Enviar(parametros.RequisitosObligatorios, formato, usuarioActual.Id, reloj.UtcAhora);

        await expedientes.GuardarCambiosAsync(cancelacion);
    }

    // Traduce el resultado del contexto Prerrevision al valor que el agregado usa para decidir el envio (D-29).
    // La decision (exigir formato aprobado) la toma Expediente.Enviar.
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
