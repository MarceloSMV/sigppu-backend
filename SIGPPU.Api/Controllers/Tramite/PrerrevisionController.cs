using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}/prerrevision")]
public class PrerrevisionController(
    PrerrevisarInformeCasoUso prerrevisar,
    ConsultarPrerrevisionCasoUso consultar,
    DescargarInformeAnotadoCasoUso descargarAnotado) : ControllerBase
{
    private const string TipoDocx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    [HttpPost]
    [Authorize(Roles = "Estudiante")]
    public async Task<IActionResult> Prerrevisar(Guid expedienteId, CancellationToken cancelacion) =>
        Ok(await prerrevisar.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion));

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Consultar(Guid expedienteId, CancellationToken cancelacion)
    {
        var resumen = await consultar.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion);
        return resumen is null ? NotFound() : Ok(resumen);
    }

    [HttpGet("informe-anotado")]
    [Authorize]
    public async Task<IActionResult> DescargarAnotado(Guid expedienteId, CancellationToken cancelacion)
    {
        var anotado = await descargarAnotado.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion);
        return File(anotado.Contenido, TipoDocx, anotado.NombreArchivo);
    }
}
