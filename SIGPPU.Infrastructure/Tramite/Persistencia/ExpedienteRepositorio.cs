using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Tramite.Persistencia;

public class ExpedienteRepositorio(SigppuDbContext contexto) : IExpedienteRepositorio
{
    public Task<Expediente?> BuscarPorIdAsync(ExpedienteId id, CancellationToken cancelacion = default) =>
        contexto.Expedientes
            .Include(e => e.Documentos)
            .Include(e => e.Versiones)
            .Include(e => e.Asignaciones)
            .FirstOrDefaultAsync(e => e.Id == id, cancelacion);

    public Task<Expediente?> BuscarActivoDelEstudianteAsync(UsuarioId estudianteId, CancellationToken cancelacion = default) =>
        contexto.Expedientes
            .FirstOrDefaultAsync(e => e.EstudianteId == estudianteId && e.Estado != EstadoExpediente.Concluido, cancelacion);

    public async Task<IReadOnlyList<Expediente>> ListarDelEstudianteAsync(UsuarioId estudianteId, CancellationToken cancelacion = default) =>
        await contexto.Expedientes.Where(e => e.EstudianteId == estudianteId).ToListAsync(cancelacion);

    public async Task<IReadOnlyList<Expediente>> ListarTodosAsync(CancellationToken cancelacion = default) =>
        await contexto.Expedientes
            .Include(e => e.Asignaciones)
            .ToListAsync(cancelacion);

    public async Task<IReadOnlyList<Expediente>> ListarPorEstadoAsync(EstadoExpediente estado, CancellationToken cancelacion = default) =>
        await contexto.Expedientes.Where(e => e.Estado == estado).ToListAsync(cancelacion);

    public async Task AgregarAsync(Expediente expediente, CancellationToken cancelacion = default) =>
        await contexto.Expedientes.AddAsync(expediente, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
