using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

using SIGPPU.Application.Identidad.Cuentas;

namespace SIGPPU.Application.Identidad;

public class ConfirmarRecuperacionCasoUso(
    ITokenRecuperacionRepositorio tokens,
    CadenaCuentas cuentas,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj)
{
    public async Task EjecutarAsync(ConfirmarRecuperacionPeticion peticion, CancellationToken cancelacion = default)
    {
        var partes = peticion.Token.Split('.', 2);
        if (partes.Length != 2 || !Guid.TryParse(partes[0], out var idValor))
        {
            throw new ExcepcionDominio("El token no es valido.");
        }

        var token = await tokens.BuscarPorIdAsync(new TokenRecuperacionId(idValor), cancelacion)
            ?? throw new ExcepcionDominio("El token no es valido.");

        if (!hashContrasenas.Verificar(token.TokenHash, partes[1]))
        {
            throw new ExcepcionDominio("El token no es valido.");
        }

        token.MarcarUsado(reloj.UtcAhora);
        await tokens.GuardarCambiosAsync(cancelacion);

        var nuevoHash = hashContrasenas.Hash(peticion.NuevaContrasena);

        var encontrada = await cuentas.BuscarPorIdAsync(token.UsuarioId, cancelacion)
            ?? throw new ExcepcionDominio("El usuario no existe.");
        encontrada.Cuenta.CambiarContrasena(nuevoHash);
        await encontrada.GuardarCambiosAsync(cancelacion);
    }
}
