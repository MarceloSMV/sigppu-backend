using System.Text;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;
using Xunit;

namespace SIGPPU.Domain.Tests.Tramite;

public class HuellaArchivoTests
{
    [Fact]
    public void RN12_calcular_la_misma_huella_para_el_mismo_contenido()
    {
        var contenido = Encoding.UTF8.GetBytes("informe de practicas");

        var huella1 = HuellaArchivo.CalcularDesde(contenido);
        var huella2 = HuellaArchivo.CalcularDesde(contenido);

        Assert.Equal(huella1, huella2);
    }

    [Fact]
    public void RN12_contenidos_distintos_producen_huellas_distintas()
    {
        var huella1 = HuellaArchivo.CalcularDesde(Encoding.UTF8.GetBytes("version 1"));
        var huella2 = HuellaArchivo.CalcularDesde(Encoding.UTF8.GetBytes("version 2"));

        Assert.NotEqual(huella1, huella2);
    }

    [Fact]
    public void Valor_invalido_lanza_excepcion()
    {
        Assert.Throws<ExcepcionDominio>(() => new HuellaArchivo("no-es-una-huella-sha256"));
    }
}
