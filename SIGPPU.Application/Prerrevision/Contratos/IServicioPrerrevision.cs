using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision.Contratos;

public interface IServicioPrerrevision
{
    Task<PrerrevisionResumenDto> PrerrevisarAsync(VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default);

    Task<PrerrevisionResumenDto?> ConsultarAsync(VersionInformeId versionId, CancellationToken cancelacion = default);

    Task<byte[]> AnotarInformeAsync(VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default);

    Task<string> ExtraerSeccionAsync(
        string claveArchivo, IReadOnlyList<string> inicios, IReadOnlyList<string> limites, int maximoCaracteres,
        CancellationToken cancelacion = default);

    Task<string> ExtraerTextoCompletoAsync(string claveArchivo, int maximoCaracteres, CancellationToken cancelacion = default);

    Task DescartarAsync(VersionInformeId versionId, CancellationToken cancelacion = default);
}
