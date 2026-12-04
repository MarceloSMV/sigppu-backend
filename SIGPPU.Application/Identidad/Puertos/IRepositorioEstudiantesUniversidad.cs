namespace SIGPPU.Application.Identidad.Puertos;

public record EstudianteUniversidadDto(
    string Codigo,
    string Nombres,
    string ApellidoPaterno,
    string ApellidoMaterno,
    string Carrera,
    int CicloActual,
    int CreditosAprobados,
    bool Activo,
    string? Correo = null);

public interface IRepositorioEstudiantesUniversidad
{
    Task<EstudianteUniversidadDto?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion = default);
}
