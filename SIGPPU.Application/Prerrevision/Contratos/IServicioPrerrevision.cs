using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision.Contratos;

public interface IServicioPrerrevision
{
    Task<PrerrevisionResumenDto> PrerrevisarAsync(VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default);

    Task<PrerrevisionResumenDto?> ConsultarAsync(VersionInformeId versionId, CancellationToken cancelacion = default);
}
