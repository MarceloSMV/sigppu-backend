using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Prerrevision;
using SIGPPU.Application.Prerrevision.Puertos;
using SIGPPU.Application.Tests.Identidad;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Prerrevision;
using SIGPPU.Domain.Tramite;
using Xunit;

namespace SIGPPU.Application.Tests.Prerrevision;

public class PrerrevisionServicioTests
{
    private static readonly ReglaPrerrevisionDto ReglaDeterminista = new(ReglaPrerrevisionId.Nuevo(), "PR-01", "Fuente", "{}");
    private static readonly ReglaPrerrevisionDto ReglaIA = new(ReglaPrerrevisionId.Nuevo(), "PR-14", "SugerenciaIA", "{}");

    [Fact]
    public async Task Modalidad_automatica_cuando_la_ia_responde()
    {
        var incumplimientoRegla = Incumplimiento.DeRegla(ReglaDeterminista.Id, "p1", "falla de formato", Severidad.Error);
        var repositorio = new PrerrevisionRepositorioFalso();
        var servicio = new PrerrevisionServicio(
            repositorio,
            new ConsultaConfiguracionFalsa([ReglaDeterminista, ReglaIA]),
            new AlmacenArchivosFalso(),
            new EvaluadorReglasDeterministasFalso([incumplimientoRegla]),
            new ExtractorTextoAnonimoFalso(),
            new ServicioIAFalso(() => [new HallazgoIADto("conclusiones", "incoherencia con objetivos", "Advertencia")]),
            new RelojSistemaFalso());

        var resumen = await servicio.PrerrevisarAsync(VersionInformeId.Nuevo(), "clave.docx");

        Assert.Equal(ModalidadPrerrevision.Automatica, resumen.Modalidad);
        Assert.Null(resumen.MotivoManual);
        Assert.Equal(2, resumen.Incumplimientos.Count);
        Assert.Single(repositorio.Guardadas);
    }

    [Fact]
    public async Task RN06_falla_ia_registra_manual_y_conserva_incumplimientos_deterministas()
    {
        var incumplimientoRegla = Incumplimiento.DeRegla(ReglaDeterminista.Id, "p1", "falla de formato", Severidad.Error);
        var repositorio = new PrerrevisionRepositorioFalso();
        var servicio = new PrerrevisionServicio(
            repositorio,
            new ConsultaConfiguracionFalsa([ReglaDeterminista, ReglaIA]),
            new AlmacenArchivosFalso(),
            new EvaluadorReglasDeterministasFalso([incumplimientoRegla]),
            new ExtractorTextoAnonimoFalso(),
            new ServicioIAFalso(() => throw new HttpRequestException("timeout")),
            new RelojSistemaFalso());

        var resumen = await servicio.PrerrevisarAsync(VersionInformeId.Nuevo(), "clave.docx");

        Assert.Equal(ModalidadPrerrevision.Manual, resumen.Modalidad);
        Assert.NotNull(resumen.MotivoManual);
        Assert.Single(resumen.Incumplimientos);
    }

    [Fact]
    public async Task RN05_sin_regla_de_ia_configurada_no_consulta_el_servicio_de_ia()
    {
        var repositorio = new PrerrevisionRepositorioFalso();
        var servicio = new PrerrevisionServicio(
            repositorio,
            new ConsultaConfiguracionFalsa([ReglaDeterminista]),
            new AlmacenArchivosFalso(),
            new EvaluadorReglasDeterministasFalso([]),
            new ExtractorTextoAnonimoFalso(),
            new ServicioIAFalso(() => throw new InvalidOperationException("no debe llamarse")),
            new RelojSistemaFalso());

        var resumen = await servicio.PrerrevisarAsync(VersionInformeId.Nuevo(), "clave.docx");

        Assert.Equal(ModalidadPrerrevision.Automatica, resumen.Modalidad);
        Assert.Empty(resumen.Incumplimientos);
    }
}
