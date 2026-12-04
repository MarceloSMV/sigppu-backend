using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;
using Xunit;

namespace SIGPPU.Domain.Tests.Configuracion;

public class ComisionTests
{
    [Fact]
    public void RF03_registra_presidente_y_docentes_integrantes()
    {
        var presidenteId = UsuarioId.Nuevo();
        var docente1 = UsuarioId.Nuevo();
        var docente2 = UsuarioId.Nuevo();

        var comision = Comision.Registrar("2026-II", presidenteId, [docente1, docente2]);

        Assert.Equal(presidenteId, comision.ObtenerPresidenteId());
        Assert.True(comision.EsIntegranteVigente(docente1));
        Assert.True(comision.Vigente);
    }

    [Fact]
    public void RN07_sin_docentes_integrantes_lanza_excepcion()
    {
        Assert.Throws<ExcepcionDominio>(() =>
            Comision.Registrar("2026-II", UsuarioId.Nuevo(), []));
    }

    [Fact]
    public void MarcarNoVigente_hace_que_ningun_integrante_este_vigente()
    {
        var comision = Comision.Registrar("2026-II", UsuarioId.Nuevo(), [UsuarioId.Nuevo()]);

        comision.MarcarNoVigente();

        Assert.False(comision.EsIntegranteVigente(comision.ObtenerPresidenteId()));
    }
}
