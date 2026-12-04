using SIGPPU.Application.Configuracion.Puertos;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Configuracion;

public record RegistrarComisionPeticion(string Periodo, UsuarioId PresidenteId, IReadOnlyList<UsuarioId> DocentesIds);

public class RegistrarComisionCasoUso(IComisionRepositorio comisiones)
{
    public async Task<ComisionId> EjecutarAsync(RegistrarComisionPeticion peticion, CancellationToken cancelacion = default)
    {
        var anterior = await comisiones.BuscarVigenteAsync(cancelacion);
        anterior?.MarcarNoVigente();

        var nueva = Comision.Registrar(peticion.Periodo, peticion.PresidenteId, peticion.DocentesIds);
        await comisiones.AgregarAsync(nueva, cancelacion);
        await comisiones.GuardarCambiosAsync(cancelacion);

        return nueva.Id;
    }
}
