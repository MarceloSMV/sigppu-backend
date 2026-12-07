using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public class ConsultaUsuariosServicio(
    IPracticanteRepositorio practicantes,
    IRepositorioEstudiantesUniversidad universidad,
    IDocenteRepositorio docentes,
    ISecretariaRepositorio secretarias) : IConsultaUsuarios
{
    public async Task<UsuarioResumenDto?> ObtenerAsync(UsuarioId id, CancellationToken cancelacion = default)
    {
        var estudiante = await practicantes.BuscarPorIdAsync(id, cancelacion);
        if (estudiante is not null)
        {
            // El nombre se lee del padron de la universidad (fuente de los datos academicos, cambio #37).
            var padron = await universidad.BuscarPorCodigoAsync(estudiante.CodigoEstudiante, cancelacion);
            return new UsuarioResumenDto(
                estudiante.Id, estudiante.Correo.Valor, padron?.NombreCompleto ?? estudiante.CodigoEstudiante, estudiante.CodigoEstudiante);
        }

        var docente = await docentes.BuscarPorIdAsync(id, cancelacion);
        if (docente is not null)
        {
            return new UsuarioResumenDto(docente.Id, docente.Correo.Valor, docente.NombreCompleto, docente.CodigoDocente);
        }

        var secretaria = await secretarias.BuscarPorIdAsync(id, cancelacion);
        return secretaria is null ? null : new UsuarioResumenDto(secretaria.Id, secretaria.Correo.Valor, secretaria.Nombres);
    }

    public async Task<IReadOnlyList<string>> CorreosSecretariaAsync(CancellationToken cancelacion = default) =>
        (await secretarias.ListarActivasAsync(cancelacion))
            .Select(s => s.Correo.Valor)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}
