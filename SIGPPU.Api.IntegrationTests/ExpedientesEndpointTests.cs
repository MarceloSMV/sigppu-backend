using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using SIGPPU.Application.Identidad;
using SIGPPU.Infrastructure.Comun.Persistencia;
using Xunit;

namespace SIGPPU.Api.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public class ExpedientesEndpointTests(FabricaPruebas fabrica)
{
    private async Task<HttpClient> ClienteAutenticadoAsync(string codigo)
    {
        var cliente = fabrica.CreateClient();
        var respuesta = await cliente.PostAsJsonAsync("/api/sesiones", new IniciarSesionPeticion(codigo, DatosSemilla.ClaveDesarrollo));
        var sesion = await respuesta.Content.ReadFromJsonAsync<IniciarSesionRespuesta>(OpcionesJsonPrueba.Instancia);
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion!.Token);
        return cliente;
    }

    private static MultipartFormDataContent CrearArchivo(string nombre, string contenido = "contenido de prueba")
    {
        var formulario = new MultipartFormDataContent();
        var bytes = new ByteArrayContent(Encoding.UTF8.GetBytes(contenido));
        bytes.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        formulario.Add(bytes, "archivo", nombre);
        return formulario;
    }

    [Fact]
    public async Task RF06_a_RF09_registra_adjunta_y_envia_un_expediente_completo()
    {
        var codigo = Guid.NewGuid().ToString("N")[..10];
        using var ambito = fabrica.Services.CreateScope();
        var contexto = ambito.ServiceProvider.GetRequiredService<SigppuDbContext>();
        var hash = ambito.ServiceProvider.GetRequiredService<SIGPPU.Application.Comun.Puertos.IHashContrasenas>();
        var estudiante = SIGPPU.Domain.Identidad.Estudiante.Registrar(
            codigo, "Estudiante", "RF09", "Prueba", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(hash.Hash(DatosSemilla.ClaveDesarrollo));
        estudiante.ActivarDirectamente();
        contexto.Estudiantes.Add(estudiante);
        await contexto.SaveChangesAsync();

        var cliente = await ClienteAutenticadoAsync(codigo);

        var registro = await cliente.PostAsJsonAsync("/api/expedientes", new
        {
            empresaNombre = "Empresa RF09 SAC",
            empresaRuc = "20123456789",
            practicaInicio = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(-4),
            practicaFin = (DateOnly?)null,
        });
        Assert.Equal(HttpStatusCode.Created, registro.StatusCode);
        var cuerpoRegistro = await registro.Content.ReadFromJsonAsync<Dictionary<string, object>>(OpcionesJsonPrueba.Instancia);
        var expedienteId = cuerpoRegistro!["id"].ToString();

        foreach (var tipo in new[] { "CartaPresentacion", "ConstanciaTrabajo", "ComprobantePago" })
        {
            var subida = await cliente.PostAsync(
                $"/api/expedientes/{expedienteId}/documentos?tipo={tipo}", CrearArchivo($"{tipo}.pdf"));
            Assert.Equal(HttpStatusCode.OK, subida.StatusCode);
        }

        var subidaInforme = await cliente.PostAsync($"/api/expedientes/{expedienteId}/versiones", CrearArchivo("informe.docx"));
        Assert.Equal(HttpStatusCode.OK, subidaInforme.StatusCode);

        var envio = await cliente.PostAsync($"/api/expedientes/{expedienteId}/envio", null);
        Assert.Equal(HttpStatusCode.OK, envio.StatusCode);

        var detalle = await cliente.GetFromJsonAsync<Dictionary<string, object>>($"/api/expedientes/{expedienteId}", OpcionesJsonPrueba.Instancia);
        Assert.Equal("Presentado", detalle!["estado"].ToString());
    }

    [Fact]
    public async Task RN03_enviar_un_expediente_incompleto_responde_422()
    {
        var codigo = Guid.NewGuid().ToString("N")[..10];
        using var ambito = fabrica.Services.CreateScope();
        var contexto = ambito.ServiceProvider.GetRequiredService<SigppuDbContext>();
        var hash = ambito.ServiceProvider.GetRequiredService<SIGPPU.Application.Comun.Puertos.IHashContrasenas>();
        var estudiante = SIGPPU.Domain.Identidad.Estudiante.Registrar(
            codigo, "Estudiante", "RN03", "Prueba", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(hash.Hash(DatosSemilla.ClaveDesarrollo));
        estudiante.ActivarDirectamente();
        contexto.Estudiantes.Add(estudiante);
        await contexto.SaveChangesAsync();

        var cliente = await ClienteAutenticadoAsync(codigo);

        var registro = await cliente.PostAsJsonAsync("/api/expedientes", new
        {
            empresaNombre = "Empresa RN03 SAC",
            empresaRuc = (string?)null,
            practicaInicio = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(-4),
            practicaFin = (DateOnly?)null,
        });
        var cuerpoRegistro = await registro.Content.ReadFromJsonAsync<Dictionary<string, object>>(OpcionesJsonPrueba.Instancia);
        var expedienteId = cuerpoRegistro!["id"].ToString();

        var envio = await cliente.PostAsync($"/api/expedientes/{expedienteId}/envio", null);
        Assert.Equal((HttpStatusCode)422, envio.StatusCode);
    }
}
