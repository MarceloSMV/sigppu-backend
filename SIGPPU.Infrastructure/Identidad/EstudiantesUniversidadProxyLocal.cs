using SIGPPU.Application.Identidad.Puertos;

namespace SIGPPU.Infrastructure.Identidad;

/// <summary>
/// Proxy local que simula la integracion con la base de datos de la universidad mientras esta no
/// existe. Implementa el mismo puerto que usaria un futuro adaptador contra el sistema real
/// (p. ej. <c>EstudiantesUniversidadProxySigu</c>), de modo que el reemplazo sea transparente para
/// los casos de uso (patron Proxy).
/// </summary>
public class EstudiantesUniversidadProxyLocal : IRepositorioEstudiantesUniversidad
{
    private const string Carrera = "Ingenieria de Sistemas";

    private static readonly List<EstudianteUniversidadDto> Datos =
    [
        new("2223010001", "Ana", "Torres", "Lopez", Carrera, 8, 160, true, null),
        new("2223010002", "Luis", "Garcia", "Diaz", Carrera, 7, 150, true, null),
        new("2223010003", "Maria", "Rojas", "Vega", Carrera, 4, 90, true, null),
        new("2223010004", "Pedro", "Quispe", "Mamani", Carrera, 9, 130, true, null),
        new("22A3010005", "Carla", "Fernandez", "Soto", Carrera, 10, 180, true, null),
        new("2223010006", "Jorge", "Huaman", "Rios", Carrera, 6, 141, true, null),
        new("2223010007", "Sofia", "Castro", "Ponce", Carrera, 8, 155, false, null),
        new("2223010103", "Marcelo Samuel", "Molina", "Vera", Carrera, 7, 150, true, "2223010103@untels.edu.pe"),
    ];

    public Task<EstudianteUniversidadDto?> BuscarPorCodigoAsync(string codigo, CancellationToken cancelacion = default) =>
        Task.FromResult(Datos.FirstOrDefault(d => d.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase)));
}
