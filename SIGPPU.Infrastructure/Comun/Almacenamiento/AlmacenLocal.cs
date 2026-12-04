using SIGPPU.Application.Comun.Puertos;

namespace SIGPPU.Infrastructure.Comun.Almacenamiento;

public class AlmacenLocal(string carpetaRaiz) : IAlmacenArchivos
{
    public async Task GuardarAsync(string clave, Stream contenido, CancellationToken cancelacion = default)
    {
        var ruta = RutaCompleta(clave);
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);

        using var destino = File.Create(ruta);
        await contenido.CopyToAsync(destino, cancelacion);
    }

    public Task<Stream> AbrirAsync(string clave, CancellationToken cancelacion = default) =>
        Task.FromResult<Stream>(File.OpenRead(RutaCompleta(clave)));

    public Task<string> ObtenerUrlTemporalAsync(string clave, TimeSpan vigencia, CancellationToken cancelacion = default) =>
        Task.FromResult($"/storage/archivos/{clave}");

    public Task EliminarAsync(string clave, CancellationToken cancelacion = default)
    {
        var ruta = RutaCompleta(clave);
        if (File.Exists(ruta))
        {
            File.Delete(ruta);
        }

        return Task.CompletedTask;
    }

    private string RutaCompleta(string clave) => Path.Combine(carpetaRaiz, clave.Replace('/', Path.DirectorySeparatorChar));
}
