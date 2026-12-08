using SIGPPU.Application.Comun.Eventos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Tramite;
using SIGPPU.Domain.Tramite.Eventos;

namespace SIGPPU.Application.Tramite.Observadores;

// Observer (RN-13): toda transicion del expediente queda en la trazabilidad dentro de la MISMA transaccion que la
// cambia. Se suscribe a la base EventoTransicionExpediente, asi una transicion nueva no puede quedar sin registro.
public class TrazabilidadObservador(IRegistroTrazabilidadRepositorio trazabilidad)
    : IObservadorAntesDeConfirmar<EventoTransicionExpediente>, IObservadorAntesDeConfirmar<ExpedienteRegistradoEvento>
{
    public Task AlOcurrirAsync(EventoTransicionExpediente evento, CancellationToken cancelacion)
    {
        var t = evento.Transicion;
        trazabilidad.Agregar(RegistroTrazabilidad.Crear(
            t.ExpedienteId, t.UsuarioId, Accion(evento), t.EstadoAnterior.ToString(), t.EstadoNuevo.ToString(), t.FechaUtc, t.Motivo));
        return Task.CompletedTask;
    }

    public Task AlOcurrirAsync(ExpedienteRegistradoEvento evento, CancellationToken cancelacion)
    {
        trazabilidad.Agregar(RegistroTrazabilidad.Crear(
            evento.ExpedienteId, evento.EstudianteId, "Expediente registrado", null, nameof(EstadoExpediente.Borrador),
            evento.FechaUtc, null));
        return Task.CompletedTask;
    }

    public const string AccionReasignacion = "Docente evaluador reasignado";

    // Texto que ve el usuario en la columna "Acción" del historial.
    public static string Accion(EventoTransicionExpediente evento) => evento switch
    {
        ExpedientePresentadoEvento => "Expediente enviado a Secretaría",
        ExpedienteDevueltoPorIncompletoEvento => "Devuelto por incompleto",
        ExpedienteRecibidoEvento => "Recibido por Secretaría",
        ExpedienteDerivadoEvento => "Derivado a la comisión",
        ExpedienteAsignadoEvento => "Docente evaluador asignado",
        ExpedienteReasignadoEvento => AccionReasignacion,
        VersionCorregidaPresentadaEvento => "Versión corregida presentada",
        InformeEvaluacionEmitidoEvento => "Informe de evaluación emitido",
        EvaluacionDevueltaAlDocenteEvento => "Evaluación devuelta al docente",
        ExpedienteObservadoEvento => "Observaciones confirmadas",
        ExpedienteAprobadoEvento => "Informe de aprobación firmado por el docente y el presidente",
        RecojoConstanciaNotificadoEvento => "Recojo de constancia notificado",
        _ => "Cambio de estado",
    };
}
