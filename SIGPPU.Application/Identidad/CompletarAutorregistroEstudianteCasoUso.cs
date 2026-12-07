using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Comun;

namespace SIGPPU.Application.Identidad;

public record CompletarAutorregistroPeticion(string CodigoEstudiante, string Contrasena);

public class CompletarAutorregistroEstudianteCasoUso(
    IPracticanteRepositorio practicantes,
    IHashContrasenas hashContrasenas,
    IRelojSistema reloj)
{
    private static readonly TimeSpan PlazoTrasVerificar = TimeSpan.FromMinutes(15);

    private const int LongitudMinimaContrasena = 8;

    public async Task EjecutarAsync(CompletarAutorregistroPeticion peticion, CancellationToken cancelacion = default)
    {
        if (string.IsNullOrWhiteSpace(peticion.Contrasena) || peticion.Contrasena.Length < LongitudMinimaContrasena)
        {
            throw new ExcepcionDominio($"La contrasena debe tener al menos {LongitudMinimaContrasena} caracteres.");
        }

        var estudiante = await practicantes.BuscarPorCodigoAsync(peticion.CodigoEstudiante, cancelacion)
            ?? throw new ExcepcionDominio("No hay un registro pendiente para este codigo.");

        estudiante.CompletarRegistro(hashContrasenas.Hash(peticion.Contrasena), reloj.UtcAhora, PlazoTrasVerificar);
        await practicantes.GuardarCambiosAsync(cancelacion);
    }
}
