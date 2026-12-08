using System.Security.Cryptography;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;

using SIGPPU.Application.Identidad.Cuentas;

namespace SIGPPU.Application.Identidad;

public class SolicitarRecuperacionCasoUso(
    CadenaCuentas cuentas,
    ITokenRecuperacionRepositorio tokens,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj,
    IServicioNotificaciones notificaciones)
{
    private static readonly TimeSpan Vigencia = TimeSpan.FromHours(1);

    // Se identifica la cuenta por su codigo (estudiante, docente o Secretaria), no por el correo: varias cuentas pueden
    // compartir correo y el codigo es unico (cambio #37). La respuesta es la misma exista o no, para no revelar codigos.
    public async Task EjecutarAsync(SolicitarRecuperacionPeticion peticion, CancellationToken cancelacion = default)
    {
        // Solo cuentas que pueden iniciar sesion (el practicante, con su registro completo).
        if (await cuentas.BuscarPorCodigoAsync(peticion.Codigo, cancelacion) is { Cuenta.PuedeIniciarSesion: true } encontrada)
        {
            await GenerarYEnviarAsync(encontrada.Cuenta.Id, encontrada.Cuenta.Correo.Valor, cancelacion);
        }
    }

    private async Task GenerarYEnviarAsync(UsuarioId id, string correo, CancellationToken cancelacion)
    {
        var secreto = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        var token = TokenRecuperacion.Generar(id, hashContrasenas.Hash(secreto), reloj.UtcAhora.Add(Vigencia));

        await tokens.AgregarAsync(token, cancelacion);
        await tokens.GuardarCambiosAsync(cancelacion);

        var tokenCompuesto = $"{token.Id.Valor}.{secreto}";
        try
        {
            await notificaciones.EnviarAsync(
                correo, CorreosIdentidad.Recuperacion(tokenCompuesto), cancelacion);
        }
        catch (Exception ex)
        {
            throw new ExcepcionServicioNoDisponible(
                "No se pudo enviar el correo de recuperación. Intenta de nuevo en unos minutos.", ex);
        }
    }
}
