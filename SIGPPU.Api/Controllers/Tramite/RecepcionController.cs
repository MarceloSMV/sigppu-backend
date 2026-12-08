using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}")]
[Authorize(Roles = "Secretaria")]
public class RecepcionController(
    RecibirExpedienteCasoUso recibir,
    DevolverPorIncompletoCasoUso devolver,
    AceptarExpedienteCasoUso aceptar) : ControllerBase
{
    [HttpPost("recepcion")]
    public async Task<IActionResult> Recepcionar(Guid expedienteId, DevolverPorIncompletoPeticion? devolucion, CancellationToken cancelacion)
    {
        if (devolucion is not null && !string.IsNullOrWhiteSpace(devolucion.Motivo))
        {
            await devolver.EjecutarAsync(new ExpedienteId(expedienteId), devolucion, cancelacion);
        }
        else
        {
            await recibir.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion);
        }

        return Ok();
    }

    // Secretaria acepta el expediente completo: queda recepcionado y derivado al presidente de la comision, con el
    // memorandum de derivacion en PDF (multipart, cambio #59).
    [HttpPost("aceptacion")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Aceptar(Guid expedienteId, IFormFile? memorandum, CancellationToken cancelacion)
    {
        await using var contenido = memorandum?.OpenReadStream();
        var subido = memorandum is null ? null : new MemorandumSubido(contenido!, memorandum.FileName);
        await aceptar.EjecutarAsync(new ExpedienteId(expedienteId), subido, cancelacion);
        return Ok();
    }
}
