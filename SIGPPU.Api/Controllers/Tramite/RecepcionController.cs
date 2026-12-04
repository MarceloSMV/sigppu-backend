using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}")]
[Authorize(Roles = "Secretaria")]
public class RecepcionController(
    RecibirExpedienteCasoUso recibir,
    DevolverPorIncompletoCasoUso devolver,
    DerivarExpedienteCasoUso derivar) : ControllerBase
{
    [HttpPost("recepcion")]
    public async Task<IActionResult> Recepcionar(Guid expedienteId, DevolverPorIncompletoPeticion? devolucion, CancellationToken cancelacion)
    {
        if (devolucion is not null && !string.IsNullOrWhiteSpace(devolucion.Motivo))
        {
            await devolver.EjecutarAsync(new ExpedienteId(expedienteId), devolucion, cancelacion);
        }
        else
        {
            await recibir.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion);
        }

        return Ok();
    }

    [HttpPost("derivaciones")]
    public async Task<IActionResult> Derivar(Guid expedienteId, DerivarPeticion? peticion, CancellationToken cancelacion)
    {
        await derivar.EjecutarAsync(new ExpedienteId(expedienteId), peticion ?? new DerivarPeticion(null), cancelacion);
        return Ok();
    }
}
