using System.Security.Cryptography;
using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public record IniciarAutorregistroPeticion(string CodigoEstudiante);

public class IniciarAutorregistroEstudianteCasoUso(
    IPracticanteRepositorio practicantes,
    IRepositorioEstudiantesUniversidad universidad,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj,
    IServicioNotificaciones notificaciones)
{
    private static readonly TimeSpan VigenciaCodigo = TimeSpan.FromMinutes(5);

    // Cambio #46: solo se registra quien la Secretaria de la Escuela habilito (tras recibir su FUTD). El padron de la
    // universidad no se modifica; se vuelve a consultar para confirmar que sigue activo y tomar su correo vigente.
    public async Task EjecutarAsync(IniciarAutorregistroPeticion peticion, CancellationToken cancelacion = default)
    {
        var estudiante = await practicantes.BuscarPorCodigoAsync(peticion.CodigoEstudiante.Trim(), cancelacion)
            ?? throw new ExcepcionDominio("Tu trámite aún no está habilitado. Presenta tu FUTD a la Secretaría de la Escuela.");

        if (estudiante.EstadoCuenta == EstadoCuenta.Habilitada)
        {
            var datos = await universidad.BuscarPorCodigoAsync(estudiante.CodigoEstudiante, cancelacion);
            if (datos is null || !datos.Activo)
            {
                throw new ExcepcionDominio(
                    "Tu código ya no figura como estudiante activo en el padrón de la universidad; comunícate con la Secretaría de la Escuela.");
            }

            if (string.IsNullOrWhiteSpace(datos.Correo))
            {
                throw new ExcepcionDominio(
                    "La universidad no tiene registrado un correo para tu código; comunícate con la Secretaría de la Escuela.");
            }

            estudiante.IniciarRegistro(datos.Correo);
        }

        await ReenviarCodigoAsync(estudiante, cancelacion);
    }

    private async Task ReenviarCodigoAsync(Practicante estudiante, CancellationToken cancelacion)
    {
        switch (estudiante.EstadoCuenta)
        {
            case EstadoCuenta.Activa:
                throw new ExcepcionDominio("Ya existe una cuenta para este codigo. Si olvidaste tu contrasena, usa la recuperacion.");
            case EstadoCuenta.Bloqueada:
                throw new ExcepcionDominio("Tu cuenta está bloqueada. Revisa tu correo o comunícate con la Secretaría de la Escuela.");
        }

        if (estudiante.GeneracionActual() >= VerificarCodigoCasoUso.LimiteGeneraciones)
        {
            estudiante.Bloquear();
            await practicantes.GuardarCambiosAsync(cancelacion);
            throw new ExcepcionDominio("Se alcanzó el límite de códigos de verificación y la cuenta fue bloqueada. Comunícate con la Secretaría de la Escuela.");
        }

        var codigoPlano = GenerarCodigoDeSeisDigitos();
        estudiante.GenerarCodigoVerificacion(hashContrasenas.Hash(codigoPlano), reloj.UtcAhora, VigenciaCodigo);
        await practicantes.GuardarCambiosAsync(cancelacion);

        await EnviarCodigoAsync(estudiante, codigoPlano, cancelacion);
    }

    private async Task EnviarCodigoAsync(Practicante estudiante, string codigoPlano, CancellationToken cancelacion)
    {
        try
        {
            await notificaciones.EnviarAsync(
                estudiante.Correo.Valor,
                CorreosIdentidad.CodigoVerificacion(codigoPlano, (int)VigenciaCodigo.TotalMinutes,
                    "Estás creando tu cuenta en SIGPPU para el trámite de prácticas preprofesionales."),
                cancelacion);
        }
        catch (Exception ex)
        {
            throw new ExcepcionServicioNoDisponible(
                "No se pudo enviar el correo con el codigo de verificacion. Intenta de nuevo en unos minutos.", ex);
        }
    }

    internal static string GenerarCodigoDeSeisDigitos() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}