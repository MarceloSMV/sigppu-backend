using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite.Servicios;

public static class CargaDocente
{
    public static int Contar(IEnumerable<Expediente> expedientes, UsuarioId docenteId) =>
        expedientes.Count(e => e.Estado != EstadoExpediente.Concluido && e.DocenteAsignadoId == docenteId);
}
