using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// Firma del informe de aprobacion con un codigo de 6 digitos enviado al correo (cambio #45): firman el docente
// evaluador (al emitir su evaluacion conforme con su informe) y el presidente (al aprobarla en nombre de la comision).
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
            Rol.Docente when expediente.DocenteAsignadoId == usuarioActual.Id && expediente.Estado == EstadoExpediente.Asignado =>
                "firmar tu informe de aprobación",
            Rol.Presidente when expediente.Estado == EstadoExpediente.EnVerificacionPresidente
                && expediente.InformeEvaluacionVigente?.Resultado == ResultadoEvaluacion.Conforme =>
                "firmar, en nombre de la comisión, el informe de aprobación",
            _ => throw new ExcepcionDominio("En este momento no hay un informe de aprobación que puedas firmar."),
        };

        var estudiante = await EstudianteDelExpediente.DescribirAsync(usuarios, expediente, cancelacion);
        return await firma.EnviarCodigoAsync(usuarioActual.Id, expedienteId.Valor, $"{accion} del expediente de {estudiante}", cancelacion);
    }
}
