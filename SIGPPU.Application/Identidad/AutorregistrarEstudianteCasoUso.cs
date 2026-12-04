using System.Security.Cryptography;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public record AutorregistroEstudiantePeticion(string CodigoEstudiante, string Contrasena);

public class AutorregistrarEstudianteCasoUso(
    IEstudianteRepositorio estudiantes,
    IRepositorioEstudiantesUniversidad universidad,
    IConsultaConfiguracion configuracion,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj,
    IServicioNotificaciones notificaciones)
{
    private static readonly TimeSpan VigenciaCodigo = TimeSpan.FromMinutes(5);

    public async Task EjecutarAsync(AutorregistroEstudiantePeticion peticion, CancellationToken cancelacion = default)
    {
        var existente = await estudiantes.BuscarPorCodigoAsync(peticion.CodigoEstudiante, cancelacion);
        if (existente is not null)
        {
            throw new ExcepcionDominio("Ya existe una cuenta para este codigo. Si olvidaste tu contrasena, usa la recuperacion.");
        }

        var datos = await universidad.BuscarPorCodigoAsync(peticion.CodigoEstudiante, cancelacion);
        if (datos is null || !datos.Activo)
        {
            throw new ExcepcionDominio("El codigo de estudiante no existe o no esta activo.");
        }

        var parametros = await configuracion.ObtenerParametrosAsync(cancelacion)
            ?? throw new ExcepcionDominio("No hay parametros configurados.");

        if (datos.CicloActual <= parametros.CicloMinimo || datos.CreditosAprobados < parametros.CreditosMinimos)
        {
            throw new ExcepcionDominio(
                $"No cumples los requisitos minimos para presentar tu informe de practicas: " +
                $"ciclo superior a {parametros.CicloMinimo} y al menos {parametros.CreditosMinimos} creditos aprobados (RN-17).");
        }

        var estudiante = Estudiante.Registrar(
            datos.Codigo, datos.Nombres, datos.ApellidoPaterno, datos.ApellidoMaterno,
            datos.Carrera, datos.CicloActual, datos.CreditosAprobados, datos.Correo);

        estudiante.CrearContrasena(hashContrasenas.Hash(peticion.Contrasena));

        var codigoPlano = GenerarCodigoDeSeisDigitos();
        estudiante.GenerarCodigoVerificacion(hashContrasenas.Hash(codigoPlano), reloj.UtcAhora, VigenciaCodigo);

        await estudiantes.AgregarAsync(estudiante, cancelacion);
        await estudiantes.GuardarCambiosAsync(cancelacion);

        await notificaciones.EnviarAsync(
            estudiante.Correo.Valor,
            "SIGPPU: codigo de verificacion",
            $"Tu codigo de verificacion es {codigoPlano}. Vence en 5 minutos.",
            cancelacion);
    }

    internal static string GenerarCodigoDeSeisDigitos() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
}
