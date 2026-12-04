using System.Security.Cryptography;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public class SolicitarRecuperacionCasoUso(
    IEstudianteRepositorio estudiantes,
    IDocenteRepositorio docentes,
    ISecretariaRepositorio secretarias,
    ITokenRecuperacionRepositorio tokens,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj,
    IServicioNotificaciones notificaciones)
{
    private static readonly TimeSpan Vigencia = TimeSpan.FromHours(1);

    public async Task EjecutarAsync(SolicitarRecuperacionPeticion peticion, CancellationToken cancelacion = default)
    {
        var estudiante = await estudiantes.BuscarPorCorreoAsync(peticion.Correo, cancelacion);
        if (estudiante is not null && estudiante.EstadoCuenta == EstadoCuenta.Activa)
        {
            await GenerarYEnviarAsync(estudiante.Id, estudiante.Correo.Valor, cancelacion);
            return;
        }

        var docente = await docentes.BuscarPorCorreoAsync(peticion.Correo, cancelacion);
        if (docente is not null && docente.Activo)
        {
            await GenerarYEnviarAsync(docente.Id, docente.Correo.Valor, cancelacion);
            return;
        }

        var secretaria = await secretarias.BuscarPorCorreoAsync(peticion.Correo, cancelacion);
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
        await notificaciones.EnviarAsync(
            correo,
            "Recuperacion de contrasena SIGPPU",
            $"Usa este token para restablecer tu contrasena (valido por una hora): {tokenCompuesto}",
            cancelacion);
    }
}
