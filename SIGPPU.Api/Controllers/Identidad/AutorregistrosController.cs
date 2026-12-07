using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGPPU.Application.Identidad;

namespace SIGPPU.Api.Controllers.Identidad;

[ApiController]
[Route("api/identidad/estudiantes/autorregistro")]
[AllowAnonymous]
public class AutorregistrosController(
    IniciarAutorregistroEstudianteCasoUso iniciarCasoUso,
    VerificarCodigoCasoUso verificarCasoUso,
    CompletarAutorregistroEstudianteCasoUso completarCasoUso) : ControllerBase
{
    [HttpPost("iniciar")]
    public async Task<IActionResult> Iniciar(IniciarAutorregistroPeticion peticion, CancellationToken cancelacion)
    {
        await iniciarCasoUso.EjecutarAsync(peticion, cancelacion);
        return Ok(new { mensaje = "Se ha enviado un codigo de verificacion a tu correo institucional." });
    }

    [HttpPost("verificar")]
    public async Task<IActionResult> Verificar(VerificarCodigoPeticion peticion, CancellationToken cancelacion)
    {
        await verificarCasoUso.EjecutarAsync(peticion, cancelacion);
        return Ok(new { mensaje = "Codigo verificado. Ahora crea tu contrasena." });
    }

    [HttpPost("completar")]
    public async Task<IActionResult> Completar(CompletarAutorregistroPeticion peticion, CancellationToken cancelacion)
    {
        await completarCasoUso.EjecutarAsync(peticion, cancelacion);
        return Ok(new { mensaje = "Cuenta creada exitosamente. Ya puedes iniciar sesion." });
    }
}
