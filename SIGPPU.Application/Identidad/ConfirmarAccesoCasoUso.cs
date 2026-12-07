using System.Security.Cryptography;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public record ConfirmarAccesoPeticion(string Token, bool FueElUsuario);

public class ConfirmarAccesoCasoUso(
    ITokenConfirmacionAccesoRepositorio tokensConfirmacion,
    ITokenDesbloqueoCuentaRepositorio tokensDesbloqueo,
    IPracticanteRepositorio practicantes,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj,
    IServicioNotificaciones notificaciones)
{
    private static readonly TimeSpan VigenciaCodigo = TimeSpan.FromMinutes(5);

    public async Task EjecutarAsync(ConfirmarAccesoPeticion peticion, CancellationToken cancelacion = default)
    {
        var partes = peticion.Token.Split('.', 2);
        if (partes.Length != 2 || !Guid.TryParse(partes[0], out var idValor))
        {
            throw new ExcepcionDominio("El token no es valido.");
        }

        var token = await tokensConfirmacion.BuscarPorIdAsync(new TokenConfirmacionAccesoId(idValor), cancelacion)
            ?? throw new ExcepcionDominio("El token no es valido.");

        if (!hashContrasenas.Verificar(token.TokenHash, partes[1]))
        {
            throw new ExcepcionDominio("El token no es valido.");
        }

        token.MarcarUsado();
        await tokensConfirmacion.GuardarCambiosAsync(cancelacion);

        var estudiante = await practicantes.BuscarPorIdAsync(token.EstudianteId, cancelacion)
            ?? throw new ExcepcionDominio("El estudiante no existe.");

        if (peticion.FueElUsuario)
        {
            estudiante.Reactivar();
            var codigoPlano = IniciarAutorregistroEstudianteCasoUso.GenerarCodigoDeSeisDigitos();
            estudiante.GenerarCodigoVerificacion(hashContrasenas.Hash(codigoPlano), reloj.UtcAhora, VigenciaCodigo);
            await practicantes.GuardarCambiosAsync(cancelacion);

            await notificaciones.EnviarAsync(
                estudiante.Correo.Valor, "SIGPPU: nuevo código de verificación",
                $"Tu cuenta fue reactivada. Tu nuevo código es {codigoPlano}. Vence en 5 minutos.", cancelacion);
        }
        else
        {
            var secreto = GenerarSecretoDeDieciseisCaracteres();
            var tokenDesbloqueo = TokenDesbloqueoCuenta.Generar(estudiante.Id, hashContrasenas.Hash(secreto));
            await tokensDesbloqueo.AgregarAsync(tokenDesbloqueo, cancelacion);
            await tokensDesbloqueo.GuardarCambiosAsync(cancelacion);

            var tokenCompuesto = $"{tokenDesbloqueo.Id.Valor}.{secreto}";
            await notificaciones.EnviarAsync(
                estudiante.Correo.Valor, "SIGPPU: desbloquea tu cuenta",
                $"Tu cuenta sigue bloqueada por seguridad. Cuando quieras, usa este enlace para desbloquearla: " +
                $"/api/identidad/cuentas/desbloquear?token={tokenCompuesto}",
                cancelacion);
        }
    }

    private static string GenerarSecretoDeDieciseisCaracteres()
    {
        const string alfabeto = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
        var bytes = RandomNumberGenerator.GetBytes(16);
        var caracteres = new char[16];
        for (var i = 0; i < caracteres.Length; i++)
        {
            caracteres[i] = alfabeto[bytes[i] % alfabeto.Length];
        }

        return new string(caracteres);
    }
}
