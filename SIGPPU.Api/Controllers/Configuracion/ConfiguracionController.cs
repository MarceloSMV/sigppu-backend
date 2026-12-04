using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Configuracion.Contratos;

namespace SIGPPU.Api.Controllers.Configuracion;

[ApiController]
[Authorize]
public class ConfiguracionController(IConsultaConfiguracion configuracion) : ControllerBase
{
    [HttpGet("api/guia/puntos")]
    public async Task<IActionResult> ConsultarPuntosGuia(CancellationToken cancelacion)
    {
        return Ok(await configuracion.ObtenerPuntosEstructuraVigentesAsync(cancelacion));
    }

    [HttpGet("api/banco-observaciones")]
    public async Task<IActionResult> ConsultarBancoObservaciones(CancellationToken cancelacion)
    {
        return Ok(await configuracion.ObtenerItemsBancoVigentesAsync(cancelacion));
    }
}
