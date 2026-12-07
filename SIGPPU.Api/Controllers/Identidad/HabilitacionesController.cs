using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Identidad;

namespace SIGPPU.Api.Controllers.Identidad;

// Panel de habilitacion de la Secretaria de la Escuela (cambio #46): busca en el padron y habilita el tramite.
[ApiController]
[Route("api/identidad/habilitaciones")]
[Authorize(Roles = "Secretaria")]
public class HabilitacionesController(HabilitacionEstudiantesCasosUso habilitacion) : ControllerBase
{
    [HttpGet("estudiantes/{codigo}")]
    public async Task<IActionResult> Buscar(string codigo, CancellationToken cancelacion) =>
        await habilitacion.BuscarAsync(codigo, cancelacion) is { } estudiante
            ? Ok(estudiante)
            : Problem(statusCode: StatusCodes.Status404NotFound, title: "No encontrado",
                detail: "El código no existe en el padrón de la universidad.");

    [HttpPost]
    public async Task<IActionResult> Habilitar(HabilitarEstudiantesPeticion peticion, CancellationToken cancelacion) =>
        Ok(await habilitacion.HabilitarAsync(peticion, cancelacion));
}
