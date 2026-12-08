using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Eventos;

// Eventos de dominio del expediente (patron Observer). Cada hecho del negocio tiene su propio evento; los observadores
// de Aplicacion reaccionan a ellos (trazabilidad RN-13, notificaciones RF-24) sin que los casos de uso los conozcan.

// Base de todos los eventos del expediente: identifican el expediente y a su estudiante.
public abstract record EventoExpediente(ExpedienteId ExpedienteId, UsuarioId EstudianteId, DateTime FechaUtc) : EventoDominio;

// Datos comunes de un cambio de estado: lo que la trazabilidad registra (RN-13).
public sealed record TransicionExpediente(
    ExpedienteId ExpedienteId,
    EstadoExpediente EstadoAnterior,
    EstadoExpediente EstadoNuevo,
    UsuarioId UsuarioId,
    DateTime FechaUtc,
    string? Motivo);

// Base de los eventos que nacen de un cambio de estado.
public abstract record EventoTransicionExpediente(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoExpediente(Transicion.ExpedienteId, EstudianteId, Transicion.FechaUtc);

// RF-09: el estudiante envio el expediente a Secretaria.
public sealed record ExpedientePresentadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-13: Secretaria lo devolvio por incompleto (el motivo viaja en la transicion).
public sealed record ExpedienteDevueltoPorIncompletoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-13: Secretaria lo recibio como completo.
public sealed record ExpedienteRecibidoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-14: derivado a la comision; espera asignacion del presidente.
public sealed record ExpedienteDerivadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-15, RN-07: el presidente asigno un docente evaluador.
public sealed record ExpedienteAsignadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// Cambio #49: el presidente retiro el expediente al docente asignado (que aun no lo evaluaba) y se lo entrego a otro.
public sealed record ExpedienteReasignadoEvento(
    TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteAnteriorId, UsuarioId DocenteNuevoId, string Motivo)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-21, RN-08: el estudiante presento la version corregida y el expediente volvio a un docente.
public sealed record VersionCorregidaPresentadaEvento(
    TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteId, int NumeroEntrega)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-17: el docente emitio el informe de evaluacion; pasa a verificacion del presidente.
public sealed record InformeEvaluacionEmitidoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-18: el presidente no estuvo conforme y devolvio la evaluacion al mismo docente (motivo en la transicion).
public sealed record EvaluacionDevueltaAlDocenteEvento(TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-18, RN-10: el presidente confirmo las observaciones del docente.
public sealed record ExpedienteObservadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-19, RN-14: aprobado con doble firma (docente evaluador + presidente, cambio #45).
public sealed record ExpedienteAprobadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId, UsuarioId DocenteEvaluadorId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-22 (cambio #45): Secretaria aviso al estudiante que recoja su constancia; el expediente concluyo.
public sealed record RecojoConstanciaNotificadoEvento(TransicionExpediente Transicion, UsuarioId EstudianteId)
    : EventoTransicionExpediente(Transicion, EstudianteId);

// RF-20: Secretaria notifico la devolucion con observaciones (no cambia el estado: sigue Observado).
// DocenteEvaluadorId: a quien volvera la version corregida; el correo se lo dice al estudiante (cambio #49).
public sealed record DevolucionRegistradaEvento(
    ExpedienteId ExpedienteId, UsuarioId EstudianteId, DateTime FechaUtc, UsuarioId UsuarioId,
    UsuarioId? DocenteEvaluadorId = null)
    : EventoExpediente(ExpedienteId, EstudianteId, FechaUtc);
