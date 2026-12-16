using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}/constancia")]
[Authorize(Roles = "Secretaria")]
public class ConstanciaController(NotificarRecojoConstanciaCasoUso notificarRecojo) : ControllerBase
{
    [HttpPost("aviso-recojo")]
    public async Task<IActionResult> NotificarRecojo(Guid expedienteId, CancellationToken cancelacion)
    {
        await notificarRecojo.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion);
        return Ok();
    }
}
