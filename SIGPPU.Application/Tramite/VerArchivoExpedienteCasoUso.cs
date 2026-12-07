using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// RN-15: autorizacion por recurso. Ven el expediente su estudiante, Secretaria y Presidente, y el docente que lo
// tiene o tuvo asignado. Para cualquier otro el expediente "no existe" (404).
internal static class AccesoExpediente
{
    public static async Task<Expediente> ObtenerVisibleAsync(
        IExpedienteRepositorio expedientes, IUsuarioActual usuarioActual, ExpedienteId expedienteId, CancellationToken cancelacion)
    {
        var expediente = await expedientes.BuscarPorIdAsync(expedienteId, cancelacion)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");

        var tieneAcceso = usuarioActual.Rol switch
        {
            Rol.Estudiante => expediente.EstudianteId == usuarioActual.Id,
            Rol.Presidente or Rol.Secretaria => true,
            Rol.Docente => expediente.DocenteAsignadoId == usuarioActual.Id
                || expediente.Asignaciones.Any(a => a.DocenteId == usuarioActual.Id),
            _ => false,
        };

        return tieneAcceso ? expediente : throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
    }
}

public record ArchivoExpedienteDto(Stream Contenido, string NombreArchivo, string TipoContenido);

public class VerArchivoExpedienteCasoUso(IExpedienteRepositorio expedientes, IAlmacenArchivos almacen, IUsuarioActual usuarioActual)
{
    private const string TipoPdf = "application/pdf";
    private const string TipoDocx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    public async Task<ArchivoExpedienteDto> DocumentoAsync(
        ExpedienteId expedienteId, DocumentoExpedienteId documentoId, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        var documento = expediente.Documentos.FirstOrDefault(d => d.Id == documentoId)
            ?? throw new ExcepcionRecursoNoEncontrado("El documento no existe.");

        return new ArchivoExpedienteDto(await almacen.AbrirAsync(documento.ClaveArchivo, cancelacion), documento.NombreOriginal, TipoPdf);
    }

    public async Task<ArchivoExpedienteDto> InformeAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        var informe = expediente.Informe ?? throw new ExcepcionRecursoNoEncontrado("El expediente aun no tiene informe.");

        return new ArchivoExpedienteDto(
            await almacen.AbrirAsync(informe.ClaveArchivo, cancelacion), $"informe-entrega-{informe.Numero}.docx", TipoDocx);
    }

    // Informe de aprobacion que adjunto el docente en una evaluacion conforme (cambio #45); cada rol solo alcanza las
    // evaluaciones que puede ver.
    public async Task<ArchivoExpedienteDto> InformeDocenteAsync(
        ExpedienteId expedienteId, InformeEvaluacionId evaluacionId, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        var archivo = EvaluacionesVisibles.Para(expediente, usuarioActual.Rol).FirstOrDefault(e => e.Id == evaluacionId)?.InformeDocente
            ?? throw new ExcepcionRecursoNoEncontrado("El informe del docente no existe.");

        return new ArchivoExpedienteDto(
            await almacen.AbrirAsync(archivo.ClaveArchivo, cancelacion), archivo.NombreOriginal, archivo.EsPdf ? TipoPdf : TipoDocx);
    }
}
