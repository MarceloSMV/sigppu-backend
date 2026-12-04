using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Authorize]
public class DevolucionesController(
    RegistrarDevolucionCasoUso registrar,
    PresentarVersionCorregidaCasoUso presentarVersion) : ControllerBase
{
    [HttpPost("api/expedientes/{expedienteId}/devoluciones")]
    [Authorize(Roles = "Secretaria")]
    public async Task<IActionResult> Registrar(Guid expedienteId, RegistrarDevolucionPeticion? peticion, CancellationToken cancelacion)
    {
        await registrar.EjecutarAsync(new ExpedienteId(expedienteId), peticion ?? new RegistrarDevolucionPeticion(null), cancelacion);
        return Ok();
    }

    [HttpPost("api/expedientes/{expedienteId}/versiones-corregidas")]
    [Authorize(Roles = "Estudiante")]
    public async Task<IActionResult> PresentarVersionCorregida(
        Guid expedienteId, IFormFile archivo, [FromQuery] Guid? docenteAlternativoId, CancellationToken cancelacion)
    {
        await using var contenido = archivo.OpenReadStream();
        await presentarVersion.EjecutarAsync(new ExpedienteId(expedienteId), contenido, archivo.FileName, docenteAlternativoId, cancelacion);
        return Ok();
    }
}
