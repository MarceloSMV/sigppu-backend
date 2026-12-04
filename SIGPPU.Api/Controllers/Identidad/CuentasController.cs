using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Identidad;

namespace SIGPPU.Api.Controllers.Identidad;

[ApiController]
[Route("api/identidad/cuentas")]
[AllowAnonymous]
public class CuentasController(DesbloquearCuentaCasoUso casoUso) : ControllerBase
{
    [HttpGet("desbloquear")]
    public async Task<IActionResult> Desbloquear([FromQuery] string token, CancellationToken cancelacion)
    {
        await casoUso.EjecutarAsync(new DesbloquearCuentaPeticion(token), cancelacion);
        return Ok();
    }
}
