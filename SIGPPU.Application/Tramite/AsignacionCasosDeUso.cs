using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Domain.Tramite.Servicios;

namespace SIGPPU.Application.Tramite;

public record AsignarPeticion(Guid DocenteId);

public record CargaDocenteDto(Guid DocenteId, int ExpedientesActivos, string? Nombre = null);

public record AsignacionPropuestaDto(bool EsReiterativo, Guid? DocentePropuestoId);

public class AsignarExpedienteCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaConfiguracion configuracion,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, AsignarPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);

        var comision = await ComisionDelTramite.ObtenerAsync(configuracion, cancelacion);
        var docenteId = new UsuarioId(peticion.DocenteId);

        expediente.Asignar(docenteId, comision, usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}

public record ReasignarPeticion(Guid DocenteId, string Motivo);

// Cambio #49: el presidente retira el expediente al docente que lo tiene pendiente y se lo entrega a otro. El avance
// que el docente anterior guardo (borrador) se borra en la misma transaccion: el nuevo empieza con el formulario vacio.
public class ReasignarDocenteCasoUso(
    IExpedienteRepositorio expedientes,
    IBorradorEvaluacionRepositorio borradores,
    IConsultaConfiguracion configuracion,
    IConsultaUsuarios usuarios,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, ReasignarPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        var comision = await ComisionDelTramite.ObtenerAsync(configuracion, cancelacion);
        var docenteNuevoId = new UsuarioId(peticion.DocenteId);
        var motivo = peticion.Motivo?.Trim() ?? string.Empty;

        // Historial (solo Secretaria y presidente): quien lo tenia, quien lo recibe y por que.
        var anterior = expediente.DocenteAsignadoId is { } id ? (await usuarios.ObtenerAsync(id, cancelacion))?.Nombres : null;
        var nuevo = (await usuarios.ObtenerAsync(docenteNuevoId, cancelacion))?.Nombres;
        var detalle = $"{anterior ?? "(docente anterior)"} → {nuevo ?? "(docente nuevo)"}. Motivo: {motivo}";

        var docenteAnteriorId = expediente.Reasignar(docenteNuevoId, comision, motivo, detalle, usuarioActual.Id, reloj.UtcAhora);
        if (await borradores.BuscarAsync(expedienteId, docenteAnteriorId, cancelacion) is { } borrador)
        {
            borradores.Eliminar(borrador);
        }

        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}

public class ConsultarCargaDocenteCasoUso(IExpedienteRepositorio expedientes, IConsultaConfiguracion configuracion, IConsultaUsuarios usuarios)
{
    public async Task<IReadOnlyList<CargaDocenteDto>> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is null)
        {
            return [];
        }

        var todos = await expedientes.ListarTodosAsync(cancelacion);
        var resultado = new List<CargaDocenteDto>();
        foreach (var docenteId in comision.DocentesIds)
        {
            var docente = await usuarios.ObtenerAsync(docenteId, cancelacion);
            resultado.Add(new CargaDocenteDto(docenteId.Valor, CargaDocente.Contar(todos, docenteId), docente?.Nombres));
        }

        return resultado;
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
