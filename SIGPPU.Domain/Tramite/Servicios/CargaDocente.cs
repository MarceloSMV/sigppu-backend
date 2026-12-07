using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Servicios;

// Servicio de dominio: carga vigente de un docente = expedientes que tiene asignados y aun no concluyen (RF-15).
public static class CargaDocente
{
    public static int Contar(IEnumerable<Expediente> expedientes, UsuarioId docenteId) =>
        expedientes.Count(e => e.Estado != EstadoExpediente.Concluido && e.DocenteAsignadoId == docenteId);
}
