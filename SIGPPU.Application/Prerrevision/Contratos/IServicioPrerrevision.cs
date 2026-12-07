using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Prerrevision.Contratos;

public interface IServicioPrerrevision
{
    Task<PrerrevisionResumenDto> PrerrevisarAsync(VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default);

    Task<PrerrevisionResumenDto?> ConsultarAsync(VersionInformeId versionId, CancellationToken cancelacion = default);

    Task<byte[]> AnotarInformeAsync(VersionInformeId versionId, string claveArchivo, CancellationToken cancelacion = default);

    // Texto anonimizado de una seccion del informe (para el asistente del docente); vacio si no se encuentra.
    Task<string> ExtraerSeccionAsync(
        string claveArchivo, IReadOnlyList<string> inicios, IReadOnlyList<string> limites, int maximoCaracteres,
        CancellationToken cancelacion = default);

    Task DescartarAsync(VersionInformeId versionId, CancellationToken cancelacion = default);
}
