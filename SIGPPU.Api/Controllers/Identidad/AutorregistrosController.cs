using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Identidad;

namespace SIGPPU.Api.Controllers.Identidad;

[ApiController]
[Route("api/identidad/estudiantes/autorregistro")]
[AllowAnonymous]
public class AutorregistrosController(AutorregistrarEstudianteCasoUso casoUso) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Autorregistrar(AutorregistroEstudiantePeticion peticion, CancellationToken cancelacion)
    {
        await casoUso.EjecutarAsync(peticion, cancelacion);
        return Ok();
    }
}
