using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public class IniciarSesionCasoUso(
    IPracticanteRepositorio practicantes,
    IRepositorioEstudiantesUniversidad universidad,
    IDocenteRepositorio docentes,
    ISecretariaRepositorio secretarias,
    IConsultaConfiguracion configuracion,
    IHashContrasenas hashContrasenas,
    IGeneradorTokenAcceso generadorToken)
{
    public async Task<IniciarSesionRespuesta> EjecutarAsync(IniciarSesionPeticion peticion, CancellationToken cancelacion = default)
    {
        var estudiante = await practicantes.BuscarPorCodigoAsync(peticion.Codigo, cancelacion);
        if (estudiante is not null)
        {
            return await IniciarSesionComoAsync(estudiante, peticion.Contrasena, cancelacion);
        }

        var docente = await docentes.BuscarPorCodigoAsync(peticion.Codigo, cancelacion);
        if (docente is not null)
        {
            return await IniciarSesionComoAsync(docente, peticion.Contrasena, cancelacion);
        }

        var secretaria = await secretarias.BuscarPorCodigoAsync(peticion.Codigo, cancelacion);
        if (secretaria is not null)
        {
            return IniciarSesionComo(secretaria, peticion.Contrasena);
        }

        throw new ExcepcionCredencialesInvalidas();
    }

    private async Task<IniciarSesionRespuesta> IniciarSesionComoAsync(Practicante estudiante, string contrasena, CancellationToken cancelacion)
    {
        if (estudiante.EstadoCuenta == EstadoCuenta.Bloqueada)
        {
            throw new ExcepcionDominio("Tu cuenta ha sido bloqueada. Revisa tu correo.");
        }

        if (estudiante.EstadoCuenta != EstadoCuenta.Activa || estudiante.HashContrasena is null
            || !hashContrasenas.Verificar(estudiante.HashContrasena, contrasena))
        {
            throw new ExcepcionCredencialesInvalidas();
        }

        var nombre = (await universidad.BuscarPorCodigoAsync(estudiante.CodigoEstudiante, cancelacion))?.NombreCompleto
            ?? estudiante.CodigoEstudiante;
        var token = generadorToken.Generar(estudiante.Id, Rol.Estudiante, nombre, out var expiraUtc);
        return new IniciarSesionRespuesta(token, expiraUtc, nombre, Rol.Estudiante);
    }

    private async Task<IniciarSesionRespuesta> IniciarSesionComoAsync(Docente docente, string contrasena, CancellationToken cancelacion)
    {
        if (!docente.Activo || !hashContrasenas.Verificar(docente.HashContrasena, contrasena))
        {
            throw new ExcepcionCredencialesInvalidas();
        }

        var comisionVigente = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        var rol = comisionVigente?.PresidenteId == docente.Id ? Rol.Presidente : Rol.Docente;

        var token = generadorToken.Generar(docente.Id, rol, docente.NombreCompleto, out var expiraUtc);
        return new IniciarSesionRespuesta(token, expiraUtc, docente.NombreCompleto, rol);
    }

    private IniciarSesionRespuesta IniciarSesionComo(Secretaria secretaria, string contrasena)
    {
        if (!secretaria.Activo || !hashContrasenas.Verificar(secretaria.HashContrasena, contrasena))
        {
            throw new ExcepcionCredencialesInvalidas();
        }

        var token = generadorToken.Generar(secretaria.Id, Rol.Secretaria, secretaria.Nombres, out var expiraUtc);
        return new IniciarSesionRespuesta(token, expiraUtc, secretaria.Nombres, Rol.Secretaria);
    }
}
