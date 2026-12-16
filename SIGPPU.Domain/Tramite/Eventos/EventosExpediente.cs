using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Eventos;

// Eventos de dominio del expediente (patron Observer). Cada hecho del negocio tiene su propio evento; los observadores
// de Aplicacion reaccionan a ellos (trazabilidad, notificaciones) sin que los casos de uso los conozcan.

public abstract record EventoExpediente(ExpedienteId ExpedienteId, UsuarioId EstudianteId, DateTime FechaUtc) : EventoDominio;

public sealed record TransicionExpediente(
    ExpedienteId ExpedienteId,
    EstadoExpediente EstadoAnterior,
    EstadoExpediente EstadoNuevo,
    UsuarioId UsuarioId,
    DateTime FechaUtc,
    string? Motivo);

public abstract record EventoTransicionExpediente(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoExpediente(Transicion.ExpedienteId, EstudianteId, Transicion.FechaUtc);

public sealed record ExpedientePresentadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record ExpedienteDevueltoPorIncompletoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record ExpedienteRecibidoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record ExpedienteDerivadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record ExpedienteAsignadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record ExpedienteReasignadoEvento(
    TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteAnteriorId, UsuarioId DocenteNuevoId, string Motivo)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record VersionCorregidaPresentadaEvento(
    TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteId, int NumeroEntrega)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record InformeEvaluacionEmitidoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record EvaluacionDevueltaAlDocenteEvento(TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record ExpedienteObservadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record ExpedienteAprobadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteEvaluadorId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record RecojoConstanciaNotificadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

public sealed record DevolucionRegistradaEvento(
    ExpedienteId ExpedienteId, UsuarioId EstudianteId, DateTime FechaUtc, UsuarioId UsuarioId,
    UsuarioId? DocenteEvaluadorId = null)
    : EventoExpediente(ExpedienteId, EstudianteId, FechaUtc);
