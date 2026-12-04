using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using Xunit;

namespace SIGPPU.Domain.Tests.Configuracion;

public class ParametrosTramiteTests
{
    [Fact]
    public void RF04_registra_los_parametros_del_tramite()
    {
        var parametros = ParametrosTramite.Registrar(
            3, 7, 20,
            [TipoDocumento.CartaPresentacion, TipoDocumento.ConstanciaTrabajo, TipoDocumento.ComprobantePago]);

        Assert.Equal(3, parametros.DuracionMinimaMeses);
        Assert.Equal(7, parametros.PlazoSubsanacionDiasHabiles);
        Assert.Equal(20, parametros.TamanoMaximoMb);
        Assert.Equal(3, parametros.RequisitosObligatorios.Count);
    }

    [Fact]
    public void Valores_no_positivos_lanzan_excepcion()
    {
        Assert.Throws<ExcepcionDominio>(() =>
            ParametrosTramite.Registrar(0, 7, 20, []));
    }
}
