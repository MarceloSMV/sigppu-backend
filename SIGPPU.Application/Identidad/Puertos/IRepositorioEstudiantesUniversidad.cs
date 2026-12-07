namespace SIGPPU.Application.Identidad.Puertos;

// Datos de un estudiante tal como los publica el sistema academico de la universidad (padron).
public record EstudianteUniversidadDto(
    string Codigo,
    string Nombres,
    string ApellidoPaterno,
    string ApellidoMaterno,
    string Carrera,
    int CicloActual,
    int CreditosAprobados,
    bool Activo,
    string? Correo)
{
    public string NombreCompleto => $"{Nombres} {ApellidoPaterno} {ApellidoMaterno}".Trim();
}

// Puerto hacia la base de datos de estudiantes de la universidad (solo lectura; SIGPPU no la modifica). Hoy lo
// implementa un adaptador sobre la tabla simulada universidad.estudiantes; para usar el sistema real basta escribir
// otro adaptador de este puerto, sin tocar el dominio ni los casos de uso (cambio #37).
public interface IRepositorioEstudiantesUniversidad
{
    Task<EstudianteUniversidadDto?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion = default);
}
