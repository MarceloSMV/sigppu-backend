using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Identidad;

namespace SIGPPU.Api.Controllers.Identidad;

[ApiController]
[Route("api/sesiones")]
[AllowAnonymous]
public class SesionesController(IniciarSesionCasoUso casoUso) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<IniciarSesionRespuesta>> Iniciar(IniciarSesionPeticion peticion, CancellationToken cancelacion)
    {
        var respuesta = await casoUso.EjecutarAsync(peticion, cancelacion);
        return Ok(respuesta);
    }
}
