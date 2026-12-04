using Microsoft.EntityFrameworkCore;
using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Infrastructure.Comun.Persistencia;

namespace SIGPPU.Infrastructure.Configuracion.Persistencia;

public class ParametrosTramiteRepositorio(SigppuDbContext contexto) : IParametrosTramiteRepositorio
{
    public async Task<ParametrosTramite?> BuscarUnicoAsync(CancellationToken cancelacion = default) =>
        (await contexto.ParametrosTramite.ToListAsync(cancelacion)).LastOrDefault();

    public async Task AgregarAsync(ParametrosTramite parametros, CancellationToken cancelacion = default) =>
        await contexto.ParametrosTramite.AddAsync(parametros, cancelacion);

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
