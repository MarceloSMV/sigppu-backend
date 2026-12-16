using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Tramite;

public sealed class ArchivoMemorandum
{
    public string ClaveArchivo { get; private set; } = string.Empty;
    public string NombreOriginal { get; private set; } = string.Empty;
    public HuellaArchivo Huella { get; private set; } = null!;
    public long TamanoBytes { get; private set; }

    private ArchivoMemorandum()
    {
    }

    public static ArchivoMemorandum Crear(string claveArchivo, string nombreOriginal, HuellaArchivo huella, long tamanoBytes)
    {
        if (string.IsNullOrWhiteSpace(claveArchivo) || string.IsNullOrWhiteSpace(nombreOriginal))
        {
            throw new ExcepcionDominio("El memorándum no es válido.");
        }

        return new ArchivoMemorandum
        {
            ClaveArchivo = claveArchivo,
            NombreOriginal = nombreOriginal,
            Huella = huella,
            TamanoBytes = tamanoBytes,
        };
    }
}
