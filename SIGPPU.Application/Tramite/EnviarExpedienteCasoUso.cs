using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class EnviarExpedienteCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IServicioPrerrevision prerrevision,
    IConsultaUsuarios usuarios,
    IServicioNotificaciones notificaciones,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await AdjuntarDocumentoCasoUso.ObtenerExpedientePropioAsync(expedientes, usuarioActual, expedienteId, cancelacion);

        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay parametros configurados.");

        var completos = expediente.TieneDocumentosCompletos(parametros.RequisitosObligatorios);
        expediente.Enviar(completos, usuarioActual.Id, reloj.UtcAhora);

        await expedientes.GuardarCambiosAsync(cancelacion);

        await EjecutarPrerrevisionSinBloquear(expediente, cancelacion);

        var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
        await NotificacionesTramite.EnviarSinBloquear(
            notificaciones, estudiante?.Correo, "SIGPPU: expediente presentado",
            "Tu expediente de practicas fue presentado y esta en revision por la Secretaria.", cancelacion);
    }

    private async Task EjecutarPrerrevisionSinBloquear(Expediente expediente, CancellationToken cancelacion)
    {
        if (expediente.Versiones.Count == 0)
        {
            return;
        }

        try
        {
            var ultimaVersion = expediente.Versiones[^1];
            await prerrevision.PrerrevisarAsync(ultimaVersion.Id, ultimaVersion.ClaveArchivo, cancelacion);
        }
        catch (Exception)
        {
            // RN-05: la prerrevision nunca bloquea ni revierte el envio del expediente.
        }
    }
}
