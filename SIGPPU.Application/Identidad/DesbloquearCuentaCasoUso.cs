using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public record DesbloquearCuentaPeticion(string Token);

public class DesbloquearCuentaCasoUso(
    ITokenDesbloqueoCuentaRepositorio tokensDesbloqueo,
    IEstudianteRepositorio estudiantes,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj,
    IServicioNotificaciones notificaciones)
{
    private static readonly TimeSpan VigenciaCodigo = TimeSpan.FromMinutes(5);

    public async Task EjecutarAsync(DesbloquearCuentaPeticion peticion, CancellationToken cancelacion = default)
    {
        var partes = peticion.Token.Split('.', 2);
        if (partes.Length != 2 || !Guid.TryParse(partes[0], out var idValor))
        {
            throw new ExcepcionDominio("El token no es valido.");
        }

        var token = await tokensDesbloqueo.BuscarPorIdAsync(new TokenDesbloqueoCuentaId(idValor), cancelacion)
            ?? throw new ExcepcionDominio("El token no es valido.");

        if (!hashContrasenas.Verificar(token.TokenHash, partes[1]))
        {
            throw new ExcepcionDominio("El token no es valido.");
        }

        token.MarcarUsado();
        await tokensDesbloqueo.GuardarCambiosAsync(cancelacion);

        var estudiante = await estudiantes.BuscarPorIdAsync(token.EstudianteId, cancelacion)
            ?? throw new ExcepcionDominio("El estudiante no existe.");

        estudiante.Reactivar();
        var codigoPlano = AutorregistrarEstudianteCasoUso.GenerarCodigoDeSeisDigitos();
        estudiante.GenerarCodigoVerificacion(hashContrasenas.Hash(codigoPlano), reloj.UtcAhora, VigenciaCodigo);
        await estudiantes.GuardarCambiosAsync(cancelacion);

        await notificaciones.EnviarAsync(
            estudiante.Correo.Valor, "SIGPPU: nuevo codigo de verificacion",
            $"Tu cuenta fue desbloqueada. Tu nuevo codigo es {codigoPlano}. Vence en 5 minutos.", cancelacion);
    }
}
