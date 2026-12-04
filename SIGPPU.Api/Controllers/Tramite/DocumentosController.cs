using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}/documentos")]
[Authorize(Roles = "Estudiante")]
public class DocumentosController(
    ConsultarExpedientesCasoUso consultar,
    AdjuntarDocumentoCasoUso adjuntar,
    RetirarDocumentoCasoUso retirar) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(Guid expedienteId, CancellationToken cancelacion)
    {
        var detalle = await consultar.ConsultarAsync(new ExpedienteId(expedienteId), cancelacion);
        return Ok(detalle.Documentos);
    }

    [HttpPost]
    public async Task<IActionResult> Adjuntar(Guid expedienteId, [FromQuery] TipoDocumento tipo, IFormFile archivo, CancellationToken cancelacion)
    {
        await using var contenido = archivo.OpenReadStream();
        await adjuntar.EjecutarAsync(
            new AdjuntarDocumentoPeticion(new ExpedienteId(expedienteId), tipo, contenido, archivo.FileName),
            cancelacion);

        return Ok();
    }

    [HttpDelete("{documentoId}")]
    public async Task<IActionResult> Retirar(Guid expedienteId, Guid documentoId, CancellationToken cancelacion)
    {
        await retirar.EjecutarAsync(new ExpedienteId(expedienteId), new DocumentoExpedienteId(documentoId), cancelacion);
        return NoContent();
    }
}
