using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Identidad.Puertos;

namespace SIGPPU.Infrastructure.Identidad.Universidad;

// Adapter: traduce las filas de la base de la universidad al contrato que usa SIGPPU (EstudianteUniversidadDto).
// Para conectar el sistema real se apunta ConnectionStrings:Universidad a su base y se ajusta este mapeo (nombres de
// tabla y columnas) o se escribe otro adaptador del puerto (p. ej. contra un servicio web); los casos de uso no cambian.
public class EstudiantesUniversidadRepositorio(UniversidadDbContext contexto) : IRepositorioEstudiantesUniversidad
{
    public async Task<EstudianteUniversidadDto?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion = default)
    {
        var fila = await contexto.Estudiantes.FirstOrDefaultAsync(e => e.Codigo == codigo, cancelacion);
        return fila is null
            ? null
            : new EstudianteUniversidadDto(
                fila.Codigo, fila.Nombres, fila.ApellidoPaterno, fila.ApellidoMaterno, fila.Carrera,
                fila.CicloActual, fila.CreditosAprobados, fila.Matriculado, fila.CorreoInstitucional);
    }
}
