using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// RF-22 (cambio #45): la constancia la elabora y firma la escuela; cuando la Secretaria la tiene, avisa al estudiante
// que la recoja y el expediente concluye. El correo lo envia el observador del evento.
public class NotificarRecojoConstanciaCasoUso(
    IExpedienteRepositorio expedientes,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await ObtenerExpedienteAsync.EjecutarAsync(expedientes, expedienteId, cancelacion);
        expediente.NotificarRecojoConstancia(usuarioActual.Id, reloj.UtcAhora);
        await expedientes.GuardarCambiosAsync(cancelacion);
    }
}
