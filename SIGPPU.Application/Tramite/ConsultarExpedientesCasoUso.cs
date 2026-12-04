using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class ConsultarExpedientesCasoUso(IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual)
{
    public async Task<IReadOnlyList<ExpedienteResumenDto>> ListarVisiblesAsync(CancellationToken cancelacion = default)
    {
        var visibles = usuarioActual.Rol switch
        {
            Rol.Estudiante => await expedientes.ListarDelEstudianteAsync(usuarioActual.Id, cancelacion),
            Rol.Docente => (await expedientes.ListarTodosAsync(cancelacion))
                .Where(e => e.DocenteAsignadoId == usuarioActual.Id)
                .ToList(),
            _ => await expedientes.ListarTodosAsync(cancelacion),
        };

        return visibles
            .Select(e => new ExpedienteResumenDto(e.Id.Valor, e.EmpresaNombre, e.Estado, e.EsReiterativo, e.FechaRegistro, e.FechaPresentacion))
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

        return new ExpedienteDetalleDto(
            expediente.Id.Valor,
            expediente.EmpresaNombre,
            expediente.EmpresaRuc,
            expediente.Estado,
            expediente.EsReiterativo,
            expediente.FechaRegistro,
            expediente.FechaPresentacion,
            expediente.Documentos.Select(d => new DocumentoExpedienteDto(d.Id.Valor, d.Tipo, d.NombreOriginal, d.TamanoBytes, d.FechaCarga)).ToList(),
            expediente.Versiones.Count);
    }
}
