using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}/evaluaciones")]
public class EvaluacionesController(EmitirInformeEvaluacionCasoUso emitir, VerificarInformeEvaluacionCasoUso verificar) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Docente")]
    public async Task<IActionResult> Emitir(Guid expedienteId, EmitirEvaluacionPeticion peticion, CancellationToken cancelacion)
    {
        await emitir.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion);
        return Ok();
    }

    [HttpPost("verificacion")]
    [Authorize(Roles = "Presidente")]
    public async Task<IActionResult> Verificar(Guid expedienteId, VerificarEvaluacionPeticion peticion, CancellationToken cancelacion)
    {
        await verificar.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion);
        return Ok();
    }
}
