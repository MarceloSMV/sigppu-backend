using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

// RF-22 (cambio #45): la Secretaria avisa al estudiante que recoja la constancia firmada por la escuela.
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
