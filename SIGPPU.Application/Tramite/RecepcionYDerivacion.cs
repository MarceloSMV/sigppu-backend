using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record DevolverPorIncompletoPeticion(string Motivo);

public record DerivarPeticion(string? ReferenciaDocumental);

public class RecibirExpedienteCasoUso(IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        expediente.Recibir(usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}

public class DevolverPorIncompletoCasoUso(IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, DevolverPorIncompletoPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        expediente.DevolverPorIncompleto(peticion.Motivo, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}

public class DerivarExpedienteCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IConsultaUsuarios usuarios,
    IServicioNotificaciones notificaciones,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, DerivarPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        expediente.Derivar(peticion.ReferenciaDocumental, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);

        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is not null)
        {
            var presidente = await usuarios.ObtenerAsync(comision.PresidenteId, cancelacion);
            await NotificacionesTramite.EnviarSinBloquear(
                notificaciones, presidente?.Correo, "SIGPPU: nuevo expediente derivado",
                $"Se derivo un expediente de la empresa {expediente.EmpresaNombre} para asignar a un docente.", cancelacion);
        }
    }
}
