using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Tramite;
using Xunit;

namespace SIGPPU.Domain.Tests.Tramite;

public class ObservacionTests
{
    [Fact]
    public void RN09_requiere_justificacion()
    {
        Assert.Throws<ExcepcionDominio>(() =>
            new Observacion(PuntoEstructuraId.Nuevo(), ItemObservacionId.Nuevo(), " "));
    }

    [Fact]
    public void RN09_se_crea_con_punto_item_y_justificacion()
    {
        var puntoId = PuntoEstructuraId.Nuevo();
        var itemId = ItemObservacionId.Nuevo();

        var observacion = new Observacion(puntoId, itemId, "Formato de fuente incorrecto");

        Assert.Equal(puntoId, observacion.PuntoEstructuraId);
        Assert.Equal(itemId, observacion.ItemObservacionId);
    }
}
