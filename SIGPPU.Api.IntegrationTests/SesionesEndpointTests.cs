using System.Net;
using System.Net.Http.Json;
using SIGPPU.Application.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;
using Xunit;

namespace SIGPPU.Api.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public class SesionesEndpointTests(FabricaPruebas fabrica)
{
    [Fact]
    public async Task RF01_login_con_usuario_semilla_devuelve_token()
    {
        var cliente = fabrica.CreateClient();

        var respuesta = await cliente.PostAsJsonAsync(
            "/api/sesiones",
            new IniciarSesionPeticion("2223010001", DatosSemilla.ClaveDesarrollo));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<IniciarSesionRespuesta>(OpcionesJsonPrueba.Instancia);
        Assert.False(string.IsNullOrWhiteSpace(cuerpo!.Token));
    }

    [Fact]
    public async Task RF01_login_con_contrasena_incorrecta_devuelve_401()
    {
        var cliente = fabrica.CreateClient();

        var respuesta = await cliente.PostAsJsonAsync(
            "/api/sesiones",
            new IniciarSesionPeticion("2223010001", "clave-incorrecta"));

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }
}
