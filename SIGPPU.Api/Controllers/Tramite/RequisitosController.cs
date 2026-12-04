using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/requisitos")]
[Authorize]
public class RequisitosController(ConsultarRequisitosCasoUso casoUso) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Consultar(CancellationToken cancelacion)
    {
        var requisitos = await casoUso.EjecutarAsync(cancelacion);
        return Ok(requisitos);
    }
}
