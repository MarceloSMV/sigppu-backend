using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIGPPU.Application.Configuracion;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Comun;
using SIGPPU.Infrastructure.Comun.Persistencia;
using Xunit;

namespace SIGPPU.Api.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public class ConfiguracionPersistenciaTests(FabricaPruebas fabrica)
{
    [Fact]
    public async Task RF03_RF04_registra_la_configuracion_y_se_consulta_por_el_contrato_publicado()
    {
        using var ambito = fabrica.Services.CreateScope();
        var contexto = ambito.ServiceProvider.GetRequiredService<SigppuDbContext>();

        var registrarComision = ambito.ServiceProvider.GetRequiredService<RegistrarComisionCasoUso>();
        var configurarGuia = ambito.ServiceProvider.GetRequiredService<ConfigurarGuiaCasoUso>();
        var configurarBanco = ambito.ServiceProvider.GetRequiredService<ConfigurarBancoObservacionesCasoUso>();
        var configurarParametros = ambito.ServiceProvider.GetRequiredService<ConfigurarParametrosCasoUso>();
        var consulta = ambito.ServiceProvider.GetRequiredService<IConsultaConfiguracion>();

        // Reusa a los docentes sembrados (no inventa integrantes nuevos): como la comision vigente
        // ahora es unica en todo el sistema (sin escuela), esta prueba reemplaza la comision vigente
        // y debe dejar la misma composicion para no afectar otras pruebas de la coleccion.
        var presidenteId = (await contexto.Docentes.FirstAsync(d => d.CodigoDocente == "jperez")).Id;
        var docenteId = (await contexto.Docentes.FirstAsync(d => d.CodigoDocente == "mquispe")).Id;

        await registrarComision.EjecutarAsync(new RegistrarComisionPeticion("2026-II", presidenteId, [docenteId]));
        await configurarGuia.EjecutarAsync(new ConfigurarGuiaPeticion(
            "01G-2026",
            [new PuntoEstructuraPeticion("1.1", "Introduccion", 1, true)],
            [new ReglaPrerrevisionPeticion("PR-01", "Fuente", "{\"nombre\":\"Arial\"}", true)]));
        await configurarBanco.EjecutarAsync(new ConfigurarBancoObservacionesPeticion(["Formato de fuente incorrecto"]));
        await configurarParametros.EjecutarAsync(new ConfigurarParametrosPeticion(
            3, 7, 20, [TipoDocumento.CartaPresentacion, TipoDocumento.ConstanciaTrabajo, TipoDocumento.ComprobantePago]));

        var comisionVigente = await consulta.ObtenerComisionVigenteAsync();
        var parametros = await consulta.ObtenerParametrosAsync();
        var puntos = await consulta.ObtenerPuntosEstructuraVigentesAsync();
        var items = await consulta.ObtenerItemsBancoVigentesAsync();
        var reglas = await consulta.ObtenerReglasActivasAsync();

        Assert.NotNull(comisionVigente);
        Assert.Equal(presidenteId, comisionVigente!.PresidenteId);
        Assert.Contains(docenteId, comisionVigente.DocentesIds);
        Assert.NotNull(parametros);
        Assert.Equal(3, parametros!.DuracionMinimaMeses);
        Assert.Contains(puntos, p => p.Codigo == "1.1");
        Assert.Contains(items, i => i.Descripcion == "Formato de fuente incorrecto");
        Assert.Contains(reglas, r => r.Codigo == "PR-01");
    }
}
