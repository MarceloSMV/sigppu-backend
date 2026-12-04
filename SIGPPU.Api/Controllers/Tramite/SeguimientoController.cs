using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Authorize]
public class SeguimientoController(ConsultarHistorialCasoUso historial, ConsultarReportesCasoUso reportes) : ControllerBase
{
    [HttpGet("api/expedientes/{expedienteId}/historial")]
    public async Task<IActionResult> Historial(Guid expedienteId, CancellationToken cancelacion)
    {
        return Ok(await historial.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion));
    }

    [HttpGet("api/reportes")]
    [Authorize(Roles = "Secretaria,Presidente")]
    public async Task<IActionResult> Reportes(CancellationToken cancelacion)
    {
        return Ok(await reportes.EjecutarAsync(cancelacion));
    }
}
