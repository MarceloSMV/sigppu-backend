using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;
using SIGPPU.Infrastructure.Comun.Persistencia;
using Xunit;

namespace SIGPPU.Api.IntegrationTests;

[Collection(ColeccionApi.Nombre)]
public class TrazabilidadPersistenciaTests(FabricaPruebas fabrica)
{
    [Fact]
    public async Task RN13_registrar_y_enviar_un_expediente_crea_la_trazabilidad_en_la_misma_transaccion()
    {
        using var ambito = fabrica.Services.CreateScope();
        var contexto = ambito.ServiceProvider.GetRequiredService<SigppuDbContext>();

        var estudianteId = UsuarioId.Nuevo();
        var ahora = DateTime.UtcNow;
        var periodo = new PeriodoPractica(DateOnly.FromDateTime(ahora).AddMonths(-4), null);
        var expediente = Expediente.Registrar(estudianteId, "Empresa de Pruebas SAC", null, periodo, 3, ahora);

        contexto.Expedientes.Add(expediente);
        await contexto.SaveChangesAsync();

        expediente.Enviar(true, estudianteId, ahora);
        await contexto.SaveChangesAsync();

        var registros = await contexto.RegistrosTrazabilidad
            .Where(r => r.ExpedienteId == expediente.Id)
            .OrderBy(r => r.FechaHora)
            .ToListAsync();

        Assert.Equal(2, registros.Count);
        Assert.Equal("Registro", registros[0].Accion);
        Assert.Equal("CambioEstado", registros[1].Accion);
        Assert.Equal(nameof(EstadoExpediente.Presentado), registros[1].EstadoNuevo);

        var expedienteRecargado = await contexto.Expedientes.FirstAsync(e => e.Id == expediente.Id);
        Assert.Equal(EstadoExpediente.Presentado, expedienteRecargado.Estado);
    }
}
