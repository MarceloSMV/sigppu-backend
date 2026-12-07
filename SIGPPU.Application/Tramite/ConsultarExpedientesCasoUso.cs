using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class ConsultarExpedientesCasoUso(IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, IConsultaUsuarios usuarios)
{
    public async Task<IReadOnlyList<ExpedienteResumenDto>> ListarVisiblesAsync(CancellationToken cancelacion = default)
    {
        var visibles = usuarioActual.Rol switch
        {
            Rol.Estudiante => await expedientes.ListarDelEstudianteAsync(usuarioActual.Id, cancelacion),
            Rol.Docente => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.DocenteAsignadoId == usuarioActual.Id)
                .ToList(),
            // Secretaria ve tambien los devueltos por incompletos (Borrador que ya se presento alguna vez), para su
            // vista "Todos"; un Borrador que nunca se envio no le concierne.
            Rol.Secretaria => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.Estado != EstadoExpediente.Borrador || e.FechaPresentacion is not null)
                .ToList(),
            // Un expediente en Borrador aun no esta en manos de la comision: no se lista.
            _ => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.Estado != EstadoExpediente.Borrador)
                .ToList(),
        };

        // Codigo y nombre del estudiante para buscar en las bandejas (contrato publicado de Identidad, una consulta por estudiante).
        var estudiantes = new Dictionary<UsuarioId, UsuarioResumenDto?>();
        foreach (var estudianteId in visibles.Select(e => e.EstudianteId).Distinct())
        {
            estudiantes[estudianteId] = await usuarios.ObtenerAsync(estudianteId, cancelacion);
        }

        return visibles
            .Select(e => new ExpedienteResumenDto(
                e.Id.Valor, e.Estado, e.EsReiterativo, e.FechaRegistro, e.FechaPresentacion,
                estudiantes[e.EstudianteId]?.Codigo, estudiantes[e.EstudianteId]?.Nombres, e.DevolucionPorNotificar))
            .ToList();
    }

    public async Task<ExpedienteDetalleDto> ConsultarAsync(ExpedienteId id, CancellationToken cancelacion = default)
    {
        var expediente = await expedientes.BuscarPorIdAsync(id, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");

        var tieneAcceso = usuarioActual.Rol switch
        {
            Rol.Estudiante => expediente.EstudianteId == usuarioActual.Id,
            Rol.Secretaria or Rol.Presidente => true,
            Rol.Docente => expediente.DocenteAsignadoId == usuarioActual.Id
                || expediente.Asignaciones.Any(a => a.DocenteId == usuarioActual.Id),
            _ => false,
        };

        if (!tieneAcceso)
        {
            throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
        }

        var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
        return new ExpedienteDetalleDto(
            expediente.Id.Valor,
            expediente.Estado,
            expediente.EsReiterativo,
            expediente.FechaRegistro,
            expediente.FechaPresentacion,
            expediente.Documentos.Select(d => new DocumentoExpedienteDto(d.Id.Valor, d.Tipo, d.NombreOriginal, d.TamanoBytes, d.FechaCarga)).ToList(),
            expediente.Informe?.Numero ?? 0,
            estudiante?.Codigo,
            estudiante?.Nombres,
            expediente.DevolucionPorNotificar);
    }
}
