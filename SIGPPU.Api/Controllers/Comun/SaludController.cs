using Microsoft.AspNetCore.Mvc;

namespace SIGPPU.Api.Controllers.Comun;

[ApiController]
[Route("api/salud")]
public class SaludController : ControllerBase
{
    [HttpGet]
    public IActionResult Consultar() => Ok(new { estado = "Operativo" });
}
