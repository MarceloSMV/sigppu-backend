using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

using SIGPPU.Application.Identidad.Cuentas;

namespace SIGPPU.Application.Identidad;

// Busca la cuenta con la cadena de cuentas (Chain of Responsibility) y la autentica con su plantilla de acceso
// (CuentaUsuario.Autenticar, Template Method); el rol y el nombre los da el eslabon que la encontro (cambio #53).
public class IniciarSesionCasoUso(
    CadenaCuentas cuentas,
    IHashContrasenas hashContrasenas,
    IGeneradorTokenAcceso generadorToken)
{
    public async Task<IniciarSesionRespuesta> EjecutarAsync(IniciarSesionPeticion peticion, CancellationToken cancelacion = default)
    {
        var encontrada = await cuentas.BuscarPorCodigoAsync(peticion.Codigo, cancelacion);
        if (encontrada is null || !encontrada.Cuenta.Autenticar(peticion.Contrasena, hashContrasenas.Verificar))
        {
            throw new ExcepcionCredencialesInvalidas();
        }

        var rol = await encontrada.RolAsync(cancelacion);
        var nombre = await encontrada.NombreAsync(cancelacion);
        var token = generadorToken.Generar(encontrada.Cuenta.Id, rol, nombre, out var expiraUtc);
        return new IniciarSesionRespuesta(token, expiraUtc, nombre, rol);
    }
}
