using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Eventos;

public sealed record ExpedienteRegistradoEvento(ExpedienteId ExpedienteId, UsuarioId EstudianteId, DateTime FechaUtc)
    : EventoExpediente(ExpedienteId, EstudianteId, FechaUtc);
