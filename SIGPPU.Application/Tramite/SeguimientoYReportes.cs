using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record HistorialItemDto(string Accion, string? EstadoAnterior, string EstadoNuevo, DateTime FechaHora, string? Detalle);

public record ReporteDto(string Estado, int Cantidad);

public class ConsultarHistorialCasoUso(IExpedienteRepositorio expedientes, IRegistroTrazabilidadRepositorio trazabilidad, IUsuarioActual usuarioActual)
{
    public async Task<IReadOnlyList<HistorialItemDto>> EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await expedientes.BuscarPorIdAsync(expedienteId, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");

        var tieneAcceso = expediente.EstudianteId == usuarioActual.Id || usuarioActual.Rol != Rol.Estudiante;
        if (!tieneAcceso)
        {
            throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
        }

        var registros = await trazabilidad.ListarPorExpedienteAsync(expedienteId, cancelacion);
        return registros.Select(r => new HistorialItemDto(r.Accion, r.EstadoAnterior, r.EstadoNuevo, r.FechaHora, r.Detalle)).ToList();
    }
}

public class ConsultarReportesCasoUso(IExpedienteRepositorio expedientes)
{
    public async Task<IReadOnlyList<ReporteDto>> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var propios = await expedientes.ListarTodosAsync(cancelacion);
        return propios
            .GroupBy(e => e.Estado)
            .Select(g => new ReporteDto(g.Key.ToString(), g.Count()))
            .ToList();
    }
}
