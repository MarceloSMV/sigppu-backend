using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Authorize(Roles = "Presidente")]
public class AsignacionesController(
    AsignarExpedienteCasoUso asignar,
    ConsultarCargaDocenteCasoUso cargaDocente,
    ProponerAsignacionCasoUso proponer) : ControllerBase
{
    [HttpGet("api/docentes/carga")]
    public async Task<IActionResult> ConsultarCarga(CancellationToken cancelacion)
    {
        return Ok(await cargaDocente.EjecutarAsync(cancelacion));
    }

    [HttpGet("api/expedientes/{expedienteId}/asignacion-propuesta")]
    public async Task<IActionResult> ConsultarPropuesta(Guid expedienteId, CancellationToken cancelacion)
    {
        return Ok(await proponer.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion));
    }

    [HttpPost("api/expedientes/{expedienteId}/asignaciones")]
    public async Task<IActionResult> Asignar(Guid expedienteId, AsignarPeticion peticion, CancellationToken cancelacion)
    {
        await asignar.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion);
        return Ok();
    }
}
