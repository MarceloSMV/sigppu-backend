using SIGPPU.Domain.Prerrevision;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision.Puertos;

public interface IClasificacionInformeRepositorio
{
    Task<ClasificacionInforme?> BuscarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default);

    Task EliminarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default);

    Task AgregarAsync(ClasificacionInforme clasificacion, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
