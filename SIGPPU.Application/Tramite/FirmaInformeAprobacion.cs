using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// Firma del informe del docente con un codigo de 6 digitos enviado al correo: de aprobacion (cambio #45) o de
// observaciones (cambio #55). Firman el docente evaluador (al emitir su evaluacion con su informe) y el presidente
// (al aceptarla en nombre de la comision).
// El codigo lo genera, envia y verifica Identidad (contrato IFirmaConCodigo); aqui solo se decide si toca firmar.
public class SolicitarCodigoFirmaCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaUsuarios usuarios,
    IFirmaConCodigo firma,
    IUsuarioActual usuarioActual)
{
    public async Task<CodigoFirmaEnviadoDto> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        var accion = usuarioActual.Rol switch
        {
            Rol.Docente when expediente.EsDocenteEvaluador(usuarioActual.Id) && expediente.Estado == EstadoExpediente.Asignado =>
                "firmar tu informe de evaluación",
            Rol.Presidente when expediente.Estado == EstadoExpediente.EnVerificacionPresidente
                && expediente.InformeEvaluacionVigente is { } vigente =>
                $"firmar, en nombre de la comisión, el {InformeEvaluacion.NombreInformeDocente(vigente.Resultado)}",
            _ => throw new ExcepcionDominio("En este momento no hay un informe que puedas firmar."),
        };

        var estudiante = await EstudianteDelExpediente.DescribirAsync(usuarios, expediente, cancelacion);
        return await firma.EnviarCodigoAsync(usuarioActual.Id, expedienteId.Valor, $"{accion} del expediente de {estudiante}", cancelacion);
    }
}
