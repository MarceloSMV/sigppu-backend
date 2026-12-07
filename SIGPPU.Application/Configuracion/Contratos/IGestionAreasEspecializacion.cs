namespace SIGPPU.Application.Configuracion.Contratos;

// Contrato publicado para que Tramite pueda agregar al catalogo el area que la IA sugirio para un informe, una vez que
// el presidente lo confirma (cambio #38). Si el area ya existe la devuelve (y la reactiva si estaba desactivada).
public interface IGestionAreasEspecializacion
{
    Task<AreaEspecializacionDto> ObtenerOCrearAsync(string nombre, string descripcion, CancellationToken cancelacion = default);
}
