using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tests.Prerrevision;

public class PrerrevisionRepositorioFalso : IPrerrevisionRepositorio
{
    private readonly List<SIGPPU.Domain.Prerrevision.Prerrevision> _prerrevisiones = [];

    public IReadOnlyList<SIGPPU.Domain.Prerrevision.Prerrevision> Guardadas => _prerrevisiones;

    public Task<SIGPPU.Domain.Prerrevision.Prerrevision?> BuscarPorVersionAsync(VersionInformeId versionId, CancellationToken cancelacion = default) =>
        Task.FromResult(_prerrevisiones.LastOrDefault(p => p.VersionInformeId == versionId));

    public Task AgregarAsync(SIGPPU.Domain.Prerrevision.Prerrevision prerrevision, CancellationToken cancelacion = default)
    {
        _prerrevisiones.Add(prerrevision);
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync(CancellationToken cancelacion = default) => Task.CompletedTask;
}

public class AlmacenArchivosFalso : IAlmacenArchivos
{
    public Task GuardarAsync(string clave, Stream contenido, CancellationToken cancelacion = default) => Task.CompletedTask;

    public Task<Stream> AbrirAsync(string clave, CancellationToken cancelacion = default) =>
        Task.FromResult<Stream>(new MemoryStream());

    public Task<string> ObtenerUrlTemporalAsync(string clave, TimeSpan vigencia, CancellationToken cancelacion = default) =>
        Task.FromResult($"/falso/{clave}");

    public Task EliminarAsync(string clave, CancellationToken cancelacion = default) => Task.CompletedTask;
}

public class EvaluadorReglasDeterministasFalso(IReadOnlyList<Incumplimiento> incumplimientos) : IEvaluadorReglasDeterministas
{
    public IReadOnlyList<Incumplimiento> Evaluar(Stream contenidoDocx, IReadOnlyList<ReglaPrerrevisionDto> reglas) => incumplimientos;
}

public class ExtractorTextoAnonimoFalso : IExtractorTextoAnonimo
{
    public string ExtraerDespuesDeCaratula(Stream contenidoDocx) => "texto sin caratula";
}

public class ServicioIAFalso(Func<IReadOnlyList<HallazgoIADto>> respuesta) : IServicioIA
{
    public Task<IReadOnlyList<HallazgoIADto>> AnalizarAsync(string textoAnonimo, CancellationToken cancelacion = default) =>
        Task.FromResult(respuesta());
}

public class ConsultaConfiguracionFalsa(IReadOnlyList<ReglaPrerrevisionDto> reglas) : IConsultaConfiguracion
{
    public Task<ComisionVigenteDto?> ObtenerComisionVigenteAsync(CancellationToken cancelacion = default) =>
        Task.FromResult<ComisionVigenteDto?>(null);

    public Task<ParametrosTramiteDto?> ObtenerParametrosAsync(CancellationToken cancelacion = default) =>
        Task.FromResult<ParametrosTramiteDto?>(null);

    public Task<IReadOnlyList<PuntoEstructuraDto>> ObtenerPuntosEstructuraVigentesAsync(CancellationToken cancelacion = default) =>
        Task.FromResult<IReadOnlyList<PuntoEstructuraDto>>([]);

    public Task<IReadOnlyList<ItemObservacionDto>> ObtenerItemsBancoVigentesAsync(CancellationToken cancelacion = default) =>
        Task.FromResult<IReadOnlyList<ItemObservacionDto>>([]);

    public Task<IReadOnlyList<ReglaPrerrevisionDto>> ObtenerReglasActivasAsync(CancellationToken cancelacion = default) =>
        Task.FromResult(reglas);
}
