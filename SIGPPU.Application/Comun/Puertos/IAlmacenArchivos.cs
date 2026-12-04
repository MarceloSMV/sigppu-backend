namespace SIGPPU.Application.Comun.Puertos;

public interface IAlmacenArchivos
{
    Task GuardarAsync(string clave, Stream contenido, CancellationToken cancelacion = default);

    Task<Stream> AbrirAsync(string clave, CancellationToken cancelacion = default);

    Task<string> ObtenerUrlTemporalAsync(string clave, TimeSpan vigencia, CancellationToken cancelacion = default);

    Task EliminarAsync(string clave, CancellationToken cancelacion = default);
}
