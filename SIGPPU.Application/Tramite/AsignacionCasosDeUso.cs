using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record AsignarPeticion(Guid DocenteId);

public record CargaDocenteDto(Guid DocenteId, int ExpedientesActivos);

public record AsignacionPropuestaDto(bool EsReiterativo, Guid? DocentePropuestoId);

public class AsignarExpedienteCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IConsultaUsuarios usuarios,
    IServicioNotificaciones notificaciones,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, AsignarPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);

        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay una comision vigente configurada.");

        var docenteId = new UsuarioId(peticion.DocenteId);
        if (!comision.DocentesIds.Contains(docenteId))
        {
            throw new ExcepcionDominio("El docente no integra la comision vigente (RN-07).");
        }

        expediente.Asignar(docenteId, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);

        var docente = await usuarios.ObtenerAsync(docenteId, cancelacion);
        await NotificacionesTramite.EnviarSinBloquear(
            notificaciones, docente?.Correo, "SIGPPU: expediente asignado",
            $"Se te asigno el expediente de la empresa {expediente.EmpresaNombre} para su evaluacion.", cancelacion);
    }
}

public class ConsultarCargaDocenteCasoUso(IExpedienteRepositorio expedientes, IConsultaConfiguracion configuracion)
{
    public async Task<IReadOnlyList<CargaDocenteDto>> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is null)
        {
            return [];
        }

        var activos = await expedientes.ListarTodosAsync(cancelacion);

        return comision.DocentesIds
            .Select(docenteId => new CargaDocenteDto(
                docenteId.Valor,
                activos.Count(e => e.Estado != EstadoExpediente.Concluido && e.DocenteAsignadoId == docenteId)))
            .ToList();
    }
}

public class ProponerAsignacionCasoUso(IExpedienteRepositorio expedientes)
{
    public async Task<AsignacionPropuestaDto> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);

        if (expediente.EsReiterativo && expediente.DocenteAsignadoId is { } docenteId)
        {
            return new AsignacionPropuestaDto(true, docenteId.Valor);
        }

        return new AsignacionPropuestaDto(false, null);
    }
}
