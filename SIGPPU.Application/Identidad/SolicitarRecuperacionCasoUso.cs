using System.Security.Cryptography;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public class SolicitarRecuperacionCasoUso(
    IPracticanteRepositorio practicantes,
    IDocenteRepositorio docentes,
    ISecretariaRepositorio secretarias,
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
        var estudiante = await practicantes.BuscarPorCodigoAsync(peticion.Codigo, cancelacion);
        if (estudiante is not null && estudiante.EstadoCuenta == EstadoCuenta.Activa)
        {
            await GenerarYEnviarAsync(estudiante.Id, estudiante.Correo.Valor, cancelacion);
            return;
        }

        var docente = await docentes.BuscarPorCodigoAsync(peticion.Codigo, cancelacion);
        if (docente is not null && docente.Activo)
        {
            await GenerarYEnviarAsync(docente.Id, docente.Correo.Valor, cancelacion);
            return;
        }

        var secretaria = await secretarias.BuscarPorCodigoAsync(peticion.Codigo, cancelacion);
        if (secretaria is not null && secretaria.Activo)
        {
            await GenerarYEnviarAsync(secretaria.Id, secretaria.Correo.Valor, cancelacion);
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
                correo,
                "SIGPPU: recuperación de contraseña",
                $"Usa este código para restablecer tu contraseña (válido por una hora): {tokenCompuesto}",
                cancelacion);
        }
        catch (Exception ex)
        {
            throw new ExcepcionServicioNoDisponible(
                "No se pudo enviar el correo de recuperación. Intenta de nuevo en unos minutos.", ex);
        }
    }
}
