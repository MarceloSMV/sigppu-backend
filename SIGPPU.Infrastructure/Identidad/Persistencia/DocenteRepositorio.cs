using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Identidad.Persistencia;

public class DocenteRepositorio(SigppuDbContext contexto) : IDocenteRepositorio
{
    public Task<Docente?> BuscarPorCorreoAsync(string correo, CancellationToken cancelacion = default)
    {
        var correoValor = new Correo(correo);
        return contexto.Docentes.FirstOrDefaultAsync(d => d.Correo == correoValor, cancelacion);
    }

    public Task<Docente?> BuscarPorCodigoAsync(string codigoDocente, CancellationToken cancelacion = default) =>
        contexto.Docentes.FirstOrDefaultAsync(d => d.CodigoDocente == codigoDocente, cancelacion);

    public Task<Docente?> BuscarPorIdAsync(UsuarioId id, CancellationToken cancelacion = default) =>
        contexto.Docentes.FirstOrDefaultAsync(d => d.Id == id, cancelacion);

    public async Task AgregarAsync(Docente docente, CancellationToken cancelacion = default) =>
        await contexto.Docentes.AddAsync(docente, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
