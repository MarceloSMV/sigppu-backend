using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using Xunit;

namespace SIGPPU.Domain.Tests.Configuracion;

public class GuiaInformeTests
{
    [Fact]
    public void RF04_registra_puntos_y_reglas_de_la_guia()
    {
        var puntos = new[] { PuntoEstructura.Crear("1.1", "Introduccion", 1, true) };
        var reglas = new[] { ReglaPrerrevision.Crear("PR-01", "Fuente", "{\"nombre\":\"Arial\"}", true) };

        var guia = GuiaInforme.Registrar("01G-2026", puntos, reglas);

        Assert.True(guia.Vigente);
        Assert.Single(guia.Puntos);
        Assert.Single(guia.Reglas);
    }

    [Fact]
    public void RF04_sin_puntos_de_estructura_lanza_excepcion()
    {
        Assert.Throws<ExcepcionDominio>(() => GuiaInforme.Registrar("01G-2026", [], []));
    }
}
