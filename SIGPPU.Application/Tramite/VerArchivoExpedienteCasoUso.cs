using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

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

    // Memorandum de derivacion (cambio #59): no existe para el estudiante (404, RN-15).
    public async Task<ArchivoExpedienteDto> MemorandumAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        var expediente = await AccesoExpediente.ObtenerVisibleAsync(expedientes, usuarioActual, expedienteId, cancelacion);
        var memorandum = expediente.MemorandumVisiblePara(usuarioActual.Rol)
            ?? throw new ExcepcionRecursoNoEncontrado("El expediente no tiene memorándum.");

        return new ArchivoExpedienteDto(await almacen.AbrirAsync(memorandum.ClaveArchivo, cancelacion), memorandum.NombreOriginal, TipoPdf);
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
