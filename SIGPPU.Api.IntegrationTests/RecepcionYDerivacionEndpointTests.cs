using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;
using Xunit;

namespace SIGPPU.Api.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public class RecepcionYDerivacionEndpointTests(FabricaPruebas fabrica)
{
    private async Task<HttpClient> ClienteAutenticadoAsync(string codigo)
    {
        var cliente = fabrica.CreateClient();
        var respuesta = await cliente.PostAsJsonAsync("/api/sesiones", new IniciarSesionPeticion(codigo, DatosSemilla.ClaveDesarrollo));
        var sesion = await respuesta.Content.ReadFromJsonAsync<IniciarSesionRespuesta>(OpcionesJsonPrueba.Instancia);
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion!.Token);
        return cliente;
    }

    [Fact]
    public async Task RF13_RF14_recibe_y_deriva_un_expediente_presentado()
    {
        using var ambito = fabrica.Services.CreateScope();
        var contexto = ambito.ServiceProvider.GetRequiredService<SigppuDbContext>();
        var hash = ambito.ServiceProvider.GetRequiredService<IHashContrasenas>();

        var codigo = Guid.NewGuid().ToString("N")[..10];
        var estudiante = Estudiante.Registrar(codigo, "Estudiante", "RF13", "Prueba", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(hash.Hash(DatosSemilla.ClaveDesarrollo));
        estudiante.ActivarDirectamente();
        contexto.Estudiantes.Add(estudiante);

        var periodo = new PeriodoPractica(DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(-4), null);
        var expediente = Expediente.Registrar(estudiante.Id, "Empresa RF13 SAC", null, periodo, 3, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.CartaPresentacion, "c1", HuellaArchivo.CalcularDesde([1]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.ConstanciaTrabajo, "c2", HuellaArchivo.CalcularDesde([2]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.ComprobantePago, "c3", HuellaArchivo.CalcularDesde([3]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarVersionInforme("c4", HuellaArchivo.CalcularDesde([4]), 10, DateTime.UtcNow);
        expediente.Enviar(true, estudiante.Id, DateTime.UtcNow);
        contexto.Expedientes.Add(expediente);
        await contexto.SaveChangesAsync();

        var secretaria = await ClienteAutenticadoAsync("mmendoza");

        var recepcion = await secretaria.PostAsync($"/api/expedientes/{expediente.Id.Valor}/recepcion", null);
        Assert.Equal(HttpStatusCode.OK, recepcion.StatusCode);

        var derivacion = await secretaria.PostAsJsonAsync(
            $"/api/expedientes/{expediente.Id.Valor}/derivaciones", new { referenciaDocumental = (string?)null });
        Assert.Equal(HttpStatusCode.OK, derivacion.StatusCode);

        var detalle = await secretaria.GetFromJsonAsync<Dictionary<string, object>>(
            $"/api/expedientes/{expediente.Id.Valor}", OpcionesJsonPrueba.Instancia);
        Assert.Equal("Derivado", detalle!["estado"].ToString());
    }

    [Fact]
    public async Task RF13_un_estudiante_no_puede_recepcionar_expedientes()
    {
        var estudiante = await ClienteAutenticadoAsync("2223010001");

        var recepcion = await estudiante.PostAsync($"/api/expedientes/{Guid.NewGuid()}/recepcion", null);

        Assert.Equal(HttpStatusCode.Forbidden, recepcion.StatusCode);
    }
}
