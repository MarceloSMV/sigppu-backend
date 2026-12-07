using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Notificaciones.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record ExpedienteVencidoDto(Guid ExpedienteId, string Estudiante);

// RN-11: marca los plazos vencidos; el aviso a cada estudiante lo encola NotificacionObservador (PlazoSubsanacionVencidoEvento)
// y el resumen a Secretaria se encola aqui, en el mismo guardado (bandeja de salida, cambio #35).
public class AlertarPlazosVencidosCasoUso(
    IExpedienteRepositorio expedientes, IConsultaUsuarios usuarios, IBandejaSalida bandeja, IRelojSistema reloj)
{
    public async Task<IReadOnlyList<ExpedienteVencidoDto>> EjecutarAsync(string? correoSecretaria, CancellationToken cancelacion = default)
    {
        var observados = await expedientes.ListarPorEstadoAsync(EstadoExpediente.Observado, cancelacion);
        var vencidos = new List<ExpedienteVencidoDto>();

        foreach (var expediente in observados)
        {
            var devolucion = expediente.DevolucionVigente;
            if (devolucion is null || devolucion.AlertaVencimientoEnviada || devolucion.FechaLimite >= reloj.UtcAhora)
            {
                continue;
            }

            expediente.MarcarAlertaDevolucionVencidaEnviada(reloj.UtcAhora);
            var estudiante = await usuarios.ObtenerAsync(expediente.EstudianteId, cancelacion);
            vencidos.Add(new ExpedienteVencidoDto(expediente.Id.Valor, EstudianteDelExpediente.Describir(estudiante)));
        }

        if (vencidos.Count > 0)
        {
            bandeja.Encolar(
                correoSecretaria, "SIGPPU: expedientes con plazo de subsanación vencido",
                "Los siguientes expedientes tienen el plazo referencial vencido:\n" +
                string.Join('\n', vencidos.Select(v => $"- {v.Estudiante}")));
            await expedientes.GuardarCambiosAsync(cancelacion);
        }

        return vencidos;
    }
}
