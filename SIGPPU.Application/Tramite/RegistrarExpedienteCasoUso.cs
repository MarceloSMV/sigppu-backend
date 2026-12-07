using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;
using SIGPPU.Domain.Tramite.Servicios;

namespace SIGPPU.Application.Tramite;

public class RegistrarExpedienteCasoUso(
    IExpedienteRepositorio expedientes,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task<ExpedienteId> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var yaTieneExpediente = await expedientes.ExisteDelEstudianteAsync(usuarioActual.Id, cancelacion);
        var expediente = RegistroExpedienteServicio.Registrar(usuarioActual.Id, yaTieneExpediente, reloj.UtcAhora);

        await expedientes.AgregarAsync(expediente, cancelacion);
        await expedientes.GuardarCambiosAsync(cancelacion);

        return expediente.Id;
    }
}
