using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Eventos;

public sealed record ExpedienteRegistradoEvento(ExpedienteId ExpedienteId, UsuarioId EstudianteId, DateTime FechaUtc) : EventoDominio;
