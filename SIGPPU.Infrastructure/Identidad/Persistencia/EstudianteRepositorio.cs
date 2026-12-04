using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class EstudianteRepositorio(SigppuDbContext contexto) : IEstudianteRepositorio
{
    public Task<Estudiante?> BuscarPorCorreoAsync(string correo, CancellationToken cancelacion = default)
    {
        var correoValor = new Correo(correo);
        return contexto.Estudiantes.FirstOrDefaultAsync(e => e.Correo == correoValor, cancelacion);
    }

    public Task<Estudiante?> BuscarPorCodigoAsync(string codigoEstudiante, CancellationToken cancelacion = default) =>
        contexto.Estudiantes.FirstOrDefaultAsync(e => e.CodigoEstudiante == codigoEstudiante, cancelacion);

    public Task<Estudiante?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default) =>
        contexto.Estudiantes.FirstOrDefaultAsync(e => e.Id == id, cancelacion);

    public async Task AgregarAsync(Estudiante estudiante, CancellationToken cancelacion = default) =>
        await contexto.Estudiantes.AddAsync(estudiante, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
