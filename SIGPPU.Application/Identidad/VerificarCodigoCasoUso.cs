using System.Security.Cryptography;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public record VerificarCodigoPeticion(string CodigoEstudiante, string Codigo);

public class VerificarCodigoCasoUso(
    IPracticanteRepositorio practicantes,
    ITokenConfirmacionAccesoRepositorio tokensConfirmacion,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj,
    IServicioNotificaciones notificaciones)
{

    public async Task EjecutarAsync(VerificarCodigoPeticion peticion, CancellationToken cancelacion = default)
    {
        var estudiante = await practicantes.BuscarPorCodigoAsync(peticion.CodigoEstudiante, cancelacion)
            ?? throw new ExcepcionDominio("No hay un registro pendiente para este codigo de estudiante.");

        if (estudiante.EstadoCuenta == EstadoCuenta.Bloqueada)
        {
            throw new ExcepcionDominio("Tu cuenta ha sido bloqueada. Revisa tu correo.");
        }

        if (estudiante.EstadoCuenta == EstadoCuenta.Activa)
        {
            throw new ExcepcionDominio("Esta cuenta ya esta activa. Inicia sesion o usa la recuperacion de contrasena.");
        }

        var resultado = estudiante.VerificarCodigo(peticion.Codigo, hashContrasenas.Verificar, reloj.UtcAhora);

        if (resultado == ResultadoVerificacionCodigo.Correcto)
        {
            await practicantes.GuardarCambiosAsync(cancelacion);
            return;
        }

        if (resultado == ResultadoVerificacionCodigo.Incorrecto)
        {
            await practicantes.GuardarCambiosAsync(cancelacion);
            throw new ExcepcionDominio("El codigo de verificacion es incorrecto.");
        }

        // Vencido o agotado: se genera otro, salvo que ya se llego al limite (RN-19, lo decide el agregado).
        var codigoPlano = CodigosAleatorios.SeisDigitos();
        if (estudiante.SolicitarNuevoCodigo(hashContrasenas.Hash(codigoPlano), reloj.UtcAhora) is null)
        {
            await practicantes.GuardarCambiosAsync(cancelacion);
            await EnviarAlertaDeSeguridadAsync(estudiante, cancelacion);
            throw new ExcepcionDominio("Se agotaron los codigos de verificacion y la cuenta fue bloqueada. Revisa tu correo.");
        }

        await practicantes.GuardarCambiosAsync(cancelacion);

        try
        {
            await notificaciones.EnviarAsync(
                estudiante.Correo.Valor,
                CorreosIdentidad.CodigoVerificacion(codigoPlano, (int)PoliticaCodigoVerificacion.Vigencia.TotalMinutes,
                    "Tu código anterior ya no es válido (venció o se agotaron sus intentos), así que te enviamos uno nuevo."),
                cancelacion);
        }
        catch (Exception ex)
        {
            throw new ExcepcionServicioNoDisponible("No se pudo enviar el nuevo codigo de verificacion. Intenta de nuevo en unos minutos.", ex);
        }

        throw new ExcepcionDominio(resultado == ResultadoVerificacionCodigo.CodigoVencido
            ? "El codigo vencio. Te enviamos uno nuevo a tu correo."
            : "Se agotaron los intentos de este codigo. Te enviamos uno nuevo a tu correo.");
    }

    private async Task EnviarAlertaDeSeguridadAsync(Practicante estudiante, CancellationToken cancelacion)
    {
        var secreto = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
        var token = TokenConfirmacionAcceso.Generar(estudiante.Id, hashContrasenas.Hash(secreto));

        await tokensConfirmacion.AgregarAsync(token, cancelacion);
        await tokensConfirmacion.GuardarCambiosAsync(cancelacion);

        var tokenCompuesto = $"{token.Id.Valor}.{secreto}";
        await notificaciones.EnviarAsync(
            estudiante.Correo.Valor, CorreosIdentidad.AlertaAcceso(tokenCompuesto), cancelacion);
    }
}
