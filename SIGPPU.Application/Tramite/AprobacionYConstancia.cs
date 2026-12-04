using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class EmitirConstanciaCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaUsuarios usuarios,
    IServicioNotificaciones notificaciones,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);

        var numero = $"CONST-{expediente.Id.Valor.ToString()[..8].ToUpperInvariant()}";
        expediente.EmitirConstancia(numero, usuarioActual.Id, reloj.UtcAhora);

        await expedientes.GuardarCambiosAsync(cancelacion);

        var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
        await NotificacionesTramite.EnviarSinBloquear(
            notificaciones, estudiante?.Correo, "SIGPPU: constancia disponible",
            "Tu constancia de practicas preprofesionales ya esta disponible para recoger en la Secretaria.", cancelacion);
    }
}
