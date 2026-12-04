using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using SIGPPU.Api.Middleware;
using Xunit;

namespace SIGPPU.Api.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public class SaludEndpointTests(FabricaPruebas fabrica)
{
    [Fact]
    public async Task Responde_200_y_propaga_el_encabezado_de_correlacion()
    {
        var cliente = fabrica.CreateClient();
        cliente.DefaultRequestHeaders.Add(CorrelacionMiddleware.Encabezado, "prueba-123");

        var respuesta = await cliente.GetAsync("/api/salud");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("prueba-123", respuesta.Headers.GetValues(CorrelacionMiddleware.Encabezado).Single());
    }

    [Fact]
    public async Task Ruta_inexistente_responde_problem_details_con_correlacion()
    {
        var cliente = fabrica.CreateClient();

        var respuesta = await cliente.GetAsync("/api/no-existe");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.True(respuesta.Headers.Contains(CorrelacionMiddleware.Encabezado));
    }
}
