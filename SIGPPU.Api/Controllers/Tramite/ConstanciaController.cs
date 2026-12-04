using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}/constancia")]
[Authorize(Roles = "Secretaria")]
public class ConstanciaController(EmitirConstanciaCasoUso emitir) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Emitir(Guid expedienteId, CancellationToken cancelacion)
    {
        await emitir.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion);
        return Ok();
    }
}
