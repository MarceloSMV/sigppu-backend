using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Identidad.Puertos;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Application.Identidad;

public class ConsultaUsuariosServicio(
    IEstudianteRepositorio estudiantes, IDocenteRepositorio docentes, ISecretariaRepositorio secretarias) : IConsultaUsuarios
{
    public async Task<UsuarioResumenDto?> ObtenerAsync(UsuarioId id, CancellationToken cancelacion = default)
    {
        var estudiante = await estudiantes.BuscarPorIdAsync(id, cancelacion);
        if (estudiante is not null)
        {
            return new UsuarioResumenDto(estudiante.Id, estudiante.Correo.Valor, estudiante.NombreCompleto);
        }

        var docente = await docentes.BuscarPorIdAsync(id, cancelacion);
        if (docente is not null)
        {
            return new UsuarioResumenDto(docente.Id, docente.Correo.Valor, docente.NombreCompleto);
        }

        var secretaria = await secretarias.BuscarPorIdAsync(id, cancelacion);
        return secretaria is null ? null : new UsuarioResumenDto(secretaria.Id, secretaria.Correo.Valor, secretaria.Nombres);
    }
}
