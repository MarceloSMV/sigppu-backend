using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Configuracion;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Api.Controllers.Configuracion;

[ApiController]
[Authorize]
public class ConfiguracionController(
    IConsultaConfiguracion configuracion,
    ConsultarDocentesComisionCasoUso docentesComision,
    DefinirAreasDocenteCasoUso definirAreas,
    ListarCatalogoAreasCasoUso listarCatalogo,
    CrearAreaEspecializacionCasoUso crearArea,
    EditarAreaEspecializacionCasoUso editarArea,
    CambiarEstadoAreaEspecializacionCasoUso cambiarEstadoArea) : ControllerBase
{
    [HttpGet("api/areas-especializacion")]
    public async Task<IActionResult> ConsultarAreas(CancellationToken cancelacion)
    {
        return Ok(await configuracion.ObtenerAreasEspecializacionAsync(cancelacion));
    }

    // Catalogo completo (con las areas desactivadas) para que el presidente lo administre (cambio #38).
    [HttpGet("api/areas-especializacion/catalogo")]
    [Authorize(Roles = "Presidente")]
    public async Task<IActionResult> ConsultarCatalogo(CancellationToken cancelacion)
    {
        return Ok(await listarCatalogo.EjecutarAsync(cancelacion));
    }

    [HttpPost("api/areas-especializacion")]
    [Authorize(Roles = "Presidente")]
    public async Task<IActionResult> CrearArea(GuardarAreaPeticion peticion, CancellationToken cancelacion)
    {
        return Ok(await crearArea.EjecutarAsync(peticion, cancelacion));
    }

    [HttpPut("api/areas-especializacion/{codigo}")]
    [Authorize(Roles = "Presidente")]
    public async Task<IActionResult> EditarArea(string codigo, GuardarAreaPeticion peticion, CancellationToken cancelacion)
    {
        return Ok(await editarArea.EjecutarAsync(codigo, peticion, cancelacion));
    }

    [HttpPut("api/areas-especializacion/{codigo}/estado")]
    [Authorize(Roles = "Presidente")]
    public async Task<IActionResult> CambiarEstadoArea(string codigo, CambiarEstadoAreaPeticion peticion, CancellationToken cancelacion)
    {
        return Ok(await cambiarEstadoArea.EjecutarAsync(codigo, peticion, cancelacion));
    }

    [HttpGet("api/comision/docentes")]
    [Authorize(Roles = "Presidente")]
    public async Task<IActionResult> ConsultarDocentesComision(CancellationToken cancelacion)
    {
        return Ok(await docentesComision.EjecutarAsync(cancelacion));
    }

    [HttpPut("api/comision/docentes/{docenteId}/areas")]
    [Authorize(Roles = "Presidente")]
    public async Task<IActionResult> DefinirAreasDocente(Guid docenteId, DefinirAreasDocentePeticion peticion, CancellationToken cancelacion)
    {
        await definirAreas.EjecutarAsync(new UsuarioId(docenteId), peticion, cancelacion);
        return NoContent();
    }

    [HttpGet("api/guia/puntos")]
    public async Task<IActionResult> ConsultarPuntosGuia(CancellationToken cancelacion)
    {
        return Ok(await configuracion.ObtenerPuntosEstructuraVigentesAsync(cancelacion));
    }
}
