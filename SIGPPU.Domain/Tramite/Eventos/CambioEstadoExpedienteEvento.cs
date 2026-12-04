using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Eventos;

public sealed record CambioEstadoExpedienteEvento(
    ExpedienteId ExpedienteId,
    EstadoExpediente EstadoAnterior,
    EstadoExpediente EstadoNuevo,
    UsuarioId UsuarioId,
    DateTime FechaUtc,
    string? Motivo) : EventoDominio;
