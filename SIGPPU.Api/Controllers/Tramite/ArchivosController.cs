using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Authorize]
public class ArchivosController(VerArchivoExpedienteCasoUso ver) : ControllerBase
{
    [HttpGet("api/expedientes/{expedienteId}/documentos/{documentoId}/archivo")]
    public async Task<IActionResult> Documento(Guid expedienteId, Guid documentoId, CancellationToken cancelacion)
    {
        var archivo = await ver.DocumentoAsync(new ExpedienteId(expedienteId), new DocumentoExpedienteId(documentoId), cancelacion);
        return File(archivo.Contenido, archivo.TipoContenido, archivo.NombreArchivo);
    }

    [HttpGet("api/expedientes/{expedienteId}/informe/archivo")]
    public async Task<IActionResult> Informe(Guid expedienteId, CancellationToken cancelacion)
    {
        var archivo = await ver.InformeAsync(new ExpedienteId(expedienteId), cancelacion);
        return File(archivo.Contenido, archivo.TipoContenido, archivo.NombreArchivo);
    }

    // Memorandum de derivacion (cambio #59): Secretaria, presidente y docente.
    [HttpGet("api/expedientes/{expedienteId}/memorandum/archivo")]
    [Authorize(Roles = "Secretaria,Presidente,Docente")]
    public async Task<IActionResult> Memorandum(Guid expedienteId, CancellationToken cancelacion)
    {
        var archivo = await ver.MemorandumAsync(new ExpedienteId(expedienteId), cancelacion);
        return File(archivo.Contenido, archivo.TipoContenido, archivo.NombreArchivo);
    }
}
