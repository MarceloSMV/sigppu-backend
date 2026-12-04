using System.Security.Claims;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Api.Seguridad;

public class UsuarioActualHttp(IHttpContextAccessor contexto) : IUsuarioActual
{
    public UsuarioId Id => new(Guid.Parse(Obtener(ClaimTypes.NameIdentifier)));

    public Rol Rol => Enum.Parse<Rol>(Obtener(ClaimTypes.Role));

    private string Obtener(string tipoClaim) =>
        contexto.HttpContext?.User.FindFirst(tipoClaim)?.Value
            ?? throw new ExcepcionAccesoNoAutorizado("No hay un usuario autenticado.");
}
