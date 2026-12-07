using SIGPPU.Domain.Prerrevision;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision.Puertos;

public interface IPrerrevisionRepositorio
{
    Task<SIGPPU.Domain.Prerrevision.Prerrevision?> BuscarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default);

    Task EliminarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default);

    Task AgregarAsync(SIGPPU.Domain.Prerrevision.Prerrevision prerrevision, CancellationToken cancelacion = default);

    Task GuardarCambiosAsync(CancellationToken cancelacion = default);
}
