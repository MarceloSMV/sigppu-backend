using System.Security.Cryptography;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public record VerificarCodigoPeticion(string CodigoEstudiante, string Codigo);

public class VerificarCodigoCasoUso(
    IEstudianteRepositorio estudiantes,
    ITokenConfirmacionAccesoRepositorio tokensConfirmacion,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj,
    IServicioNotificaciones notificaciones)
{
    public const int LimiteGeneraciones = 5;
    private static readonly TimeSpan VigenciaCodigo = TimeSpan.FromMinutes(5);

    public async Task<bool> EjecutarAsync(VerificarCodigoPeticion peticion, CancellationToken cancelacion = default)
    {
        var estudiante = await estudiantes.BuscarPorCodigoAsync(peticion.CodigoEstudiante, cancelacion)
            ?? throw new ExcepcionDominio("El codigo de estudiante no existe.");

        if (estudiante.EstadoCuenta == EstadoCuenta.Bloqueada)
        {
            throw new ExcepcionDominio("Tu cuenta ha sido bloqueada. Revisa tu correo.");
        }

        var resultado = estudiante.VerificarCodigo(peticion.Codigo, hashContrasenas.Verificar, reloj.UtcAhora);

        if (resultado is ResultadoVerificacionCodigo.Correcto or ResultadoVerificacionCodigo.Incorrecto)
        {
            await estudiantes.GuardarCambiosAsync(cancelacion);
            return resultado == ResultadoVerificacionCodigo.Correcto;
        }

        if (estudiante.GeneracionActual() >= LimiteGeneraciones)
        {
            estudiante.Bloquear();
            await estudiantes.GuardarCambiosAsync(cancelacion);
            await EnviarAlertaDeSeguridadAsync(estudiante, cancelacion);
        }
        else
        {
            var codigoPlano = AutorregistrarEstudianteCasoUso.GenerarCodigoDeSeisDigitos();
            estudiante.GenerarCodigoVerificacion(hashContrasenas.Hash(codigoPlano), reloj.UtcAhora, VigenciaCodigo);
            await estudiantes.GuardarCambiosAsync(cancelacion);

            await notificaciones.EnviarAsync(
                estudiante.Correo.Valor,
                "SIGPPU: nuevo codigo de verificacion",
                $"Tu codigo anterior vencio. Tu nuevo codigo es {codigoPlano}. Vence en 5 minutos.",
                cancelacion);
        }

        return false;
    }

    private async Task EnviarAlertaDeSeguridadAsync(Estudiante estudiante, CancellationToken cancelacion)
    {
        var secreto = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
        var token = TokenConfirmacionAcceso.Generar(estudiante.Id, hashContrasenas.Hash(secreto));

        await tokensConfirmacion.AgregarAsync(token, cancelacion);
        await tokensConfirmacion.GuardarCambiosAsync(cancelacion);

        var tokenCompuesto = $"{token.Id.Valor}.{secreto}";
        await notificaciones.EnviarAsync(
            estudiante.Correo.Valor,
            "SIGPPU: alguien esta intentando acceder a tu cuenta",
            "Alguien agoto los intentos de verificacion de tu cuenta. ¿Fuiste tu? " +
            $"Si: /api/identidad/verificaciones/confirmar-acceso?token={tokenCompuesto}&respuesta=si " +
            $"No: /api/identidad/verificaciones/confirmar-acceso?token={tokenCompuesto}&respuesta=no",
            cancelacion);
    }
}
