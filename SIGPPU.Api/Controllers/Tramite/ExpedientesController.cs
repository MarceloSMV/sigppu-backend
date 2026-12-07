using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes")]
[Authorize]
public class ExpedientesController(
    RegistrarExpedienteCasoUso registrar,
    ConsultarExpedientesCasoUso consultar,
    EnviarExpedienteCasoUso enviar) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Estudiante")]
    public async Task<IActionResult> Registrar(CancellationToken cancelacion)
    {
        // Cambio #30: sin cuerpo; el expediente se abre para el estudiante autenticado y pasa directo a la carga de documentos.
        var id = await registrar.EjecutarAsync(cancelacion);
        return CreatedAtAction(nameof(ConsultarUno), new { id = id.Valor }, new { id = id.Valor });
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancelacion)
    {
        var expedientes = await consultar.ListarVisiblesAsync(cancelacion);
        return Ok(expedientes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ConsultarUno(Guid id, CancellationToken cancelacion)
    {
        var detalle = await consultar.ConsultarAsync(new ExpedienteId(id), cancelacion);
        return Ok(detalle);
    }

    [HttpPost("{id}/envio")]
    [Authorize(Roles = "Estudiante")]
    public async Task<IActionResult> Enviar(Guid id, CancellationToken cancelacion)
    {
        await enviar.EjecutarAsync(new ExpedienteId(id), cancelacion);
        return Ok();
    }
}
