using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Prerrevision;

namespace SIGPPU.Api.Controllers.Prerrevision;

[ApiController]
[Route("api/orientacion")]
[AllowAnonymous]
public class OrientacionController(OrientacionRequisitosCasoUso orientacion) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<OrientacionRequisitosDto>> Obtener(CancellationToken cancelacion) =>
        Ok(await orientacion.ObtenerAsync(cancelacion));

    [HttpPost("preguntas")]
    public async Task<ActionResult<RespuestaOrientacionDto>> Preguntar(PreguntaOrientacionCuerpo cuerpo, CancellationToken cancelacion) =>
        Ok(await orientacion.PreguntarAsync(cuerpo.Pregunta, cancelacion));
}

public record PreguntaOrientacionCuerpo(string? Pregunta);
