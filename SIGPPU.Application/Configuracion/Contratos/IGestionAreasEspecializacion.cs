namespace SIGPPU.Application.Configuracion.Contratos;

public interface IGestionAreasEspecializacion
{
    Task<AreaEspecializacionDto> ObtenerOCrearAsync(string nombre, string descripcion, CancellationToken cancelacion = default);
}
