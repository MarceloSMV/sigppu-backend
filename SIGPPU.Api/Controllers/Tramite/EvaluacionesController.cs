using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SIGPPU.Application.Tramite;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Api.Controllers.Tramite;

[ApiController]
[Route("api/expedientes/{expedienteId}/evaluaciones")]
public class EvaluacionesController(
    EmitirInformeEvaluacionCasoUso emitir,
    VerificarInformeEvaluacionCasoUso verificar,
    SugerirEvaluacionPuntoCasoUso sugerir,
    ConsultarEvaluacionesCasoUso consultar,
    InformeConObservacionesCasoUso informeConObservaciones,
    BorradorEvaluacionCasosUso borrador,
    SolicitarCodigoFirmaCasoUso solicitarCodigo,
    VerArchivoExpedienteCasoUso verArchivo,
    IOptions<JsonOptions> json) : ControllerBase
{
    // Envia al correo del docente o del presidente el codigo para firmar el informe de aprobacion (cambio #45).
    [HttpPost("firma/codigo")]
    [Authorize(Roles = "Docente,Presidente")]
    public async Task<IActionResult> SolicitarCodigoFirma(Guid expedienteId, CancellationToken cancelacion) =>
        Ok(await solicitarCodigo.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion));

    // Informe de aprobacion que adjunto el docente en una evaluacion conforme.
    [HttpGet("{evaluacionId:guid}/informe-docente")]
    [Authorize]
    public async Task<IActionResult> InformeDocente(Guid expedienteId, Guid evaluacionId, CancellationToken cancelacion)
    {
        var archivo = await verArchivo.InformeDocenteAsync(new ExpedienteId(expedienteId), new InformeEvaluacionId(evaluacionId), cancelacion);
        return File(archivo.Contenido, archivo.TipoContenido, archivo.NombreArchivo);
    }

    // Progreso guardado de la evaluacion del docente (204 si no hay).
    [HttpGet("borrador")]
    [Authorize(Roles = "Docente")]
    public async Task<IActionResult> ObtenerBorrador(Guid expedienteId, CancellationToken cancelacion) =>
        await borrador.ObtenerAsync(new ExpedienteId(expedienteId), cancelacion) is { } dto ? Ok(dto) : NoContent();

    [HttpPut("borrador")]
    [Authorize(Roles = "Docente")]
    public async Task<IActionResult> GuardarBorrador(Guid expedienteId, GuardarBorradorEvaluacionPeticion peticion, CancellationToken cancelacion) =>
        Ok(await borrador.GuardarAsync(new ExpedienteId(expedienteId), peticion, cancelacion));


    // Cada rol ve las evaluaciones que le corresponden (el estudiante, solo tras la notificacion de la devolucion).
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Listar(Guid expedienteId, CancellationToken cancelacion) =>
        Ok(await consultar.EjecutarAsync(new ExpedienteId(expedienteId), cancelacion));

    // Informe vigente con las observaciones de una evaluacion como comentarios de Word.
    [HttpGet("informe-con-observaciones")]
    [Authorize]
    public async Task<IActionResult> InformeConObservaciones(Guid expedienteId, Guid? evaluacionId, CancellationToken cancelacion)
    {
        var archivo = await informeConObservaciones.EjecutarAsync(new ExpedienteId(expedienteId), evaluacionId, cancelacion);
        return File(archivo.Contenido, archivo.TipoContenido, archivo.NombreArchivo);
    }

    // Evaluacion con observaciones (JSON).
    [HttpPost]
    [Consumes("application/json")]
    [Authorize(Roles = "Docente")]
    public async Task<IActionResult> Emitir(Guid expedienteId, EmitirEvaluacionPeticion peticion, CancellationToken cancelacion)
    {
        await emitir.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion: cancelacion);
        return Ok();
    }

    // Evaluacion conforme con el informe de aprobacion del docente y su codigo de firma (multipart, cambio #45).
    // "resultados" lleva el mismo JSON que la variante anterior.
    [HttpPost]
    [Consumes("multipart/form-data")]
    [Authorize(Roles = "Docente")]
    public async Task<IActionResult> EmitirConInforme(
        Guid expedienteId, [FromForm] string resultados, IFormFile? archivo, [FromForm] string? codigoFirma, CancellationToken cancelacion)
    {
        EmitirEvaluacionPeticion? peticion;
        try
        {
            peticion = JsonSerializer.Deserialize<EmitirEvaluacionPeticion>(resultados, json.Value.JsonSerializerOptions);
        }
        catch (JsonException)
        {
            peticion = null;
        }

        if (peticion?.Resultados is null)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Resultados no validos",
                detail: "El campo resultados debe contener la evaluacion en JSON.");
        }

        await using var contenido = archivo?.OpenReadStream();
        var informe = archivo is null ? null : new InformeDocenteSubido(contenido!, archivo.FileName);
        await emitir.EjecutarAsync(new ExpedienteId(expedienteId), peticion, informe, codigoFirma, cancelacion);
        return Ok();
    }

    [HttpPost("sugerencias/{puntoEstructuraId}")]
    [Authorize(Roles = "Docente")]
    public async Task<IActionResult> Sugerir(Guid expedienteId, Guid puntoEstructuraId, CancellationToken cancelacion) =>
        Ok(await sugerir.EjecutarAsync(new ExpedienteId(expedienteId), puntoEstructuraId, cancelacion));

    [HttpPost("verificacion")]
    [Authorize(Roles = "Presidente")]
    public async Task<IActionResult> Verificar(Guid expedienteId, VerificarEvaluacionPeticion peticion, CancellationToken cancelacion)
    {
        await verificar.EjecutarAsync(new ExpedienteId(expedienteId), peticion, cancelacion);
        return Ok();
    }
}
