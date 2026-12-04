using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Identidad;

namespace SIGPPU.Api.Controllers.Identidad;

[ApiController]
[Route("api/recuperaciones")]
[AllowAnonymous]
public class RecuperacionesController(
    SolicitarRecuperacionCasoUso solicitar,
    ConfirmarRecuperacionCasoUso confirmar) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Solicitar(SolicitarRecuperacionPeticion peticion, CancellationToken cancelacion)
    {
        await solicitar.EjecutarAsync(peticion, cancelacion);
        return Ok();
    }

    [HttpPost("{token}/confirmacion")]
    public async Task<IActionResult> Confirmar(string token, ConfirmarRecuperacionCuerpo cuerpo, CancellationToken cancelacion)
    {
        await confirmar.EjecutarAsync(new ConfirmarRecuperacionPeticion(token, cuerpo.NuevaContrasena), cancelacion);
        return Ok();
    }
}

public record ConfirmarRecuperacionCuerpo(string NuevaContrasena);
