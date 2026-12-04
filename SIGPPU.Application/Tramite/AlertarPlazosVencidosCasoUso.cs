using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record ExpedienteVencidoDto(Guid ExpedienteId, string EmpresaNombre);

public class AlertarPlazosVencidosCasoUso(
    IExpedienteRepositorio expedientes, IConsultaUsuarios usuarios, IServicioNotificaciones notificaciones, IRelojSistema reloj)
{
    public async Task<IReadOnlyList<ExpedienteVencidoDto>> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var observados = await expedientes.ListarPorEstadoAsync(EstadoExpediente.Observado, cancelacion);
        var vencidos = new List<ExpedienteVencidoDto>();

        foreach (var expediente in observados)
        {
            var devolucion = expediente.Devoluciones.LastOrDefault();
            if (devolucion is null || devolucion.AlertaVencimientoEnviada || devolucion.FechaLimite >= reloj.UtcAhora)
            {
                continue;
            }

            expediente.MarcarAlertaDevolucionVencidaEnviada();
            vencidos.Add(new ExpedienteVencidoDto(expediente.Id.Valor, expediente.EmpresaNombre));

            var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
            await NotificacionesTramite.EnviarSinBloquear(
                notificaciones, estudiante?.Correo, "SIGPPU: plazo de subsanacion vencido",
                "El plazo referencial para subsanar las observaciones de tu informe ha vencido. Contacta a la Secretaria.",
                cancelacion);
        }

        if (vencidos.Count > 0)
        {
            await expedientes.GuardarCambiosAsync(cancelacion);
        }

        return vencidos;
    }
}
