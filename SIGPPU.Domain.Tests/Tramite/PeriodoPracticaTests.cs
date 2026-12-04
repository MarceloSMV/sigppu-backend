using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;
using Xunit;

namespace SIGPPU.Domain.Tests.Tramite;

public class PeriodoPracticaTests
{
    [Fact]
    public void RN02_rechaza_menos_de_tres_meses()
    {
        var periodo = new PeriodoPractica(new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 15));

        Assert.False(periodo.CumpleDuracionMinima(3, new DateOnly(2026, 2, 15)));
    }

    [Fact]
    public void RN02_acepta_exactamente_tres_meses()
    {
        var periodo = new PeriodoPractica(new DateOnly(2026, 1, 1), null);

        Assert.True(periodo.CumpleDuracionMinima(3, new DateOnly(2026, 4, 1)));
    }

    [Fact]
    public void Fecha_fin_anterior_a_inicio_lanza_excepcion()
    {
        Assert.Throws<ExcepcionDominio>(() => new PeriodoPractica(new DateOnly(2026, 3, 1), new DateOnly(2026, 1, 1)));
    }
}
