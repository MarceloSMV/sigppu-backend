using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;
using Xunit;

namespace SIGPPU.Api.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public class AsignacionEndpointTests(FabricaPruebas fabrica)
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
    public async Task RF15_RF16_el_presidente_asigna_un_docente_de_la_comision_vigente()
    {
        using var ambito = fabrica.Services.CreateScope();
        var contexto = ambito.ServiceProvider.GetRequiredService<SigppuDbContext>();
        var hash = ambito.ServiceProvider.GetRequiredService<IHashContrasenas>();

        var estudiante = Estudiante.Registrar(
            Guid.NewGuid().ToString("N")[..10], "Estudiante", "RF15", "Prueba", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(hash.Hash(DatosSemilla.ClaveDesarrollo));
        estudiante.ActivarDirectamente();
        contexto.Estudiantes.Add(estudiante);

        var periodo = new PeriodoPractica(DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(-4), null);
        var expediente = Expediente.Registrar(estudiante.Id, "Empresa RF15 SAC", null, periodo, 3, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.CartaPresentacion, "c1", HuellaArchivo.CalcularDesde([1]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.ConstanciaTrabajo, "c2", HuellaArchivo.CalcularDesde([2]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.ComprobantePago, "c3", HuellaArchivo.CalcularDesde([3]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarVersionInforme("c4", HuellaArchivo.CalcularDesde([4]), 10, DateTime.UtcNow);
        expediente.Enviar(true, estudiante.Id, DateTime.UtcNow);
        expediente.Recibir(estudiante.Id, DateTime.UtcNow);
        expediente.Derivar(null, estudiante.Id, DateTime.UtcNow);
        contexto.Expedientes.Add(expediente);
        await contexto.SaveChangesAsync();

        var docente1 = await contexto.Docentes.FirstAsync(d => d.Correo == new Correo("mquispe@untels.edu.pe"));

        var presidente = await ClienteAutenticadoAsync("jperez");

        var propuesta = await presidente.GetFromJsonAsync<Dictionary<string, object>>(
            $"/api/expedientes/{expediente.Id.Valor}/asignacion-propuesta", OpcionesJsonPrueba.Instancia);
        Assert.Equal("False", propuesta!["esReiterativo"].ToString());

        var asignacion = await presidente.PostAsJsonAsync(
            $"/api/expedientes/{expediente.Id.Valor}/asignaciones", new { docenteId = docente1.Id.Valor });
        Assert.Equal(HttpStatusCode.OK, asignacion.StatusCode);

        var carga = await presidente.GetFromJsonAsync<List<Dictionary<string, object>>>("/api/docentes/carga", OpcionesJsonPrueba.Instancia);
        var cargaDocente1 = carga!.Single(c => c["docenteId"].ToString() == docente1.Id.Valor.ToString());
        Assert.True(int.Parse(cargaDocente1["expedientesActivos"].ToString()!) >= 1);
    }

    [Fact]
    public async Task RN07_no_asigna_un_docente_ajeno_a_la_comision()
    {
        using var ambito = fabrica.Services.CreateScope();
        var contexto = ambito.ServiceProvider.GetRequiredService<SigppuDbContext>();
        var hash = ambito.ServiceProvider.GetRequiredService<IHashContrasenas>();

        var estudiante = Estudiante.Registrar(
            Guid.NewGuid().ToString("N")[..10], "Estudiante", "RN07", "Prueba", "Ingenieria de Sistemas", 8, 160);
        estudiante.CrearContrasena(hash.Hash(DatosSemilla.ClaveDesarrollo));
        estudiante.ActivarDirectamente();
        contexto.Estudiantes.Add(estudiante);

        var periodo = new PeriodoPractica(DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(-4), null);
        var expediente = Expediente.Registrar(estudiante.Id, "Empresa RN07 SAC", null, periodo, 3, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.CartaPresentacion, "c1", HuellaArchivo.CalcularDesde([1]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.ConstanciaTrabajo, "c2", HuellaArchivo.CalcularDesde([2]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarDocumento(SIGPPU.Domain.Comun.TipoDocumento.ComprobantePago, "c3", HuellaArchivo.CalcularDesde([3]), "a.pdf", 10, DateTime.UtcNow);
        expediente.AdjuntarVersionInforme("c4", HuellaArchivo.CalcularDesde([4]), 10, DateTime.UtcNow);
        expediente.Enviar(true, estudiante.Id, DateTime.UtcNow);
        expediente.Recibir(estudiante.Id, DateTime.UtcNow);
        expediente.Derivar(null, estudiante.Id, DateTime.UtcNow);
        contexto.Expedientes.Add(expediente);
        await contexto.SaveChangesAsync();

        var presidente = await ClienteAutenticadoAsync("jperez");

        var asignacion = await presidente.PostAsJsonAsync(
            $"/api/expedientes/{expediente.Id.Valor}/asignaciones", new { docenteId = Guid.NewGuid() });

        Assert.Equal((HttpStatusCode)422, asignacion.StatusCode);
    }
}
