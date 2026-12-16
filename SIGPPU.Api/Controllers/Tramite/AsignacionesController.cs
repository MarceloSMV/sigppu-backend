using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Authorize(Roles = "Presidente")]
public class AsignacionesController(
    AsignarExpedienteCasoUso asignar,
    ReasignarDocenteCasoUso reasignar,
    ConsultarCargaDocenteCasoUso cargaDocente,
    ProponerAsignacionCasoUso proponer,
    ClasificarInformeCasoUso clasificar,
    CorregirClasificacionCasoUso corregirClasificacion,
    CrearAreaYClasificarInformeCasoUso crearAreaYClasificar,
    SugerirDocentesCasoUso sugerirDocentes) : ControllerBase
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

    [HttpGet("api/expedientes/{expedienteId}/docentes-sugeridos")]
    public async Task<IActionResult> DocentesSugeridos(Guid expedienteId, CancellationToken cancelacion)
    {
        return Ok(await sugerirDocentes.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion));
    }

    [HttpPost("api/expedientes/{expedienteId}/clasificacion")]
    public async Task<IActionResult> Clasificar(Guid expedienteId, CancellationToken cancelacion)
    {
        return Ok(await clasificar.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion));
    }

    [HttpPut("api/expedientes/{expedienteId}/clasificacion")]
    public async Task<IActionResult> CorregirClasificacion(
        Guid expedienteId, CorregirClasificacionPeticion peticion, CancellationToken cancelacion)
    {
        return Ok(await corregirClasificacion.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion));
    }

    [HttpPost("api/expedientes/{expedienteId}/clasificacion/area-nueva")]
    public async Task<IActionResult> CrearAreaYClasificar(
        Guid expedienteId, CrearAreaParaInformePeticion peticion, CancellationToken cancelacion)
    {
        return Ok(await crearAreaYClasificar.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion));
    }

    [HttpPost("api/expedientes/{expedienteId}/asignaciones")]
    public async Task<IActionResult> Asignar(Guid expedienteId, AsignarPeticion peticion, CancellationToken cancelacion)
    {
        await asignar.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion);
        return Ok();
    }

    [HttpPost("api/expedientes/{expedienteId}/reasignacion")]
    public async Task<IActionResult> Reasignar(Guid expedienteId, ReasignarPeticion peticion, CancellationToken cancelacion)
    {
        await reasignar.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion);
        return Ok();
    }
}
