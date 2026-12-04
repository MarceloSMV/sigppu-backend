using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Identidad;

namespace SIGPPU.Api.Controllers.Identidad;

[ApiController]
[Route("api/identidad/verificaciones")]
[AllowAnonymous]
public class VerificacionesController(VerificarCodigoCasoUso verificar, ConfirmarAccesoCasoUso confirmarAcceso) : ControllerBase
{
    [HttpPost("confirmar")]
    public async Task<IActionResult> Confirmar(VerificarCodigoPeticion peticion, CancellationToken cancelacion)
    {
        var correcto = await verificar.EjecutarAsync(peticion, cancelacion);
        return correcto ? Ok() : StatusCode(StatusCodes.Status422UnprocessableEntity);
    }

    [HttpGet("confirmar-acceso")]
    public async Task<IActionResult> ConfirmarAcceso([FromQuery] string token, [FromQuery] string respuesta, CancellationToken cancelacion)
    {
        await confirmarAcceso.EjecutarAsync(
            new ConfirmarAccesoPeticion(token, respuesta.Equals("si", StringComparison.OrdinalIgnoreCase)), cancelacion);
        return Ok();
    }
}
