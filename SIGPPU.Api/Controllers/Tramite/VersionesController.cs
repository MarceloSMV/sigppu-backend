using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}/versiones")]
public class VersionesController(AdjuntarVersionInformeCasoUso adjuntar, ConsultarPrerrevisionCasoUso consultarPrerrevision) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Estudiante")]
    public async Task<IActionResult> Adjuntar(Guid expedienteId, IFormFile archivo, CancellationToken cancelacion)
    {
        await using var contenido = archivo.OpenReadStream();
        await adjuntar.EjecutarAsync(
            new AdjuntarInformePeticion(new ExpedienteId(expedienteId), contenido, archivo.FileName),
            cancelacion);

        return Ok();
    }

    [HttpGet("{numero}/prerrevision")]
    [Authorize]
    public async Task<IActionResult> ConsultarPrerrevision(Guid expedienteId, int numero, CancellationToken cancelacion)
    {
        var resumen = await consultarPrerrevision.EjecutarAsync(new ExpedienteId(expedienteId), numero, cancelacion);
        return resumen is null ? NotFound() : Ok(resumen);
    }
}
