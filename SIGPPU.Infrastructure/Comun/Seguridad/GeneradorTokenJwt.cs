using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Infrastructure.Comun.Seguridad;

public class GeneradorTokenJwt(IOptions<JwtOpciones> opciones) : IGeneradorTokenAcceso
{
    public string Generar(UsuarioId id, Rol rol, string nombres, out DateTime expiraUtc)
    {
        var configuracion = opciones.Value;
        expiraUtc = DateTime.UtcNow.AddMinutes(configuracion.MinutosExpiracion);

        var claves = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracion.Clave));
        var credenciales = new SigningCredentials(claves, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, id.Valor.ToString()),
            new(ClaimTypes.Role, rol.ToString()),
            new(ClaimTypes.Name, nombres),
        };

        var token = new JwtSecurityToken(
            configuracion.Emisor,
            configuracion.Audiencia,
            claims,
            expires: expiraUtc,
            signingCredentials: credenciales);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
