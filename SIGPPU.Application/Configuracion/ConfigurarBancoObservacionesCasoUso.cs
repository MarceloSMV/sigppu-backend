using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Configuracion;

namespace SIGPPU.Application.Configuracion;

public record ConfigurarBancoObservacionesPeticion(IReadOnlyList<string> Descripciones);

public class ConfigurarBancoObservacionesCasoUso(IBancoObservacionesRepositorio bancos)
{
    public async Task<BancoObservacionesId> EjecutarAsync(ConfigurarBancoObservacionesPeticion peticion, CancellationToken cancelacion = default)
    {
        var anterior = await bancos.BuscarVigenteAsync(cancelacion);
        anterior?.MarcarNoVigente();

        var items = peticion.Descripciones.Select(d => ItemObservacion.Crear(d));
        var nuevo = BancoObservaciones.Registrar(items);

        await bancos.AgregarAsync(nuevo, cancelacion);
        await bancos.GuardarCambiosAsync(cancelacion);

        return nuevo.Id;
    }
}
