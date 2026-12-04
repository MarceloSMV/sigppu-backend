using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Prerrevision.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public class ConsultarPrerrevisionCasoUso(
    IExpedienteRepositorio expedientes, IServicioPrerrevision prerrevision, IUsuarioActual usuarioActual)
{
    public async Task<PrerrevisionResumenDto?> EjecutarAsync(ExpedienteId expedienteId, int numeroVersion, CancellationToken cancelacion = default)
    {
        var expediente = await expedientes.BuscarPorIdAsync(expedienteId, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");

        var tieneAcceso = usuarioActual.Rol switch
        {
            Rol.Estudiante => expediente.EstudianteId == usuarioActual.Id,
            Rol.Presidente or Rol.Secretaria => true,
            Rol.Docente => expediente.DocenteAsignadoId == usuarioActual.Id
                || expediente.Asignaciones.Any(a => a.DocenteId == usuarioActual.Id),
            _ => false,
        };

        if (!tieneAcceso)
        {
            throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
        }

        var version = expediente.Versiones.FirstOrDefault(v => v.Numero == numeroVersion)
            ?? throw new ExcepcionRecursoNoEncontrado("La version del informe no existe.");

        return await prerrevision.ConsultarAsync(version.Id, cancelacion);
    }
}
