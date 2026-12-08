using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Tramite;

// Memorandum de derivacion (cambio #59): PDF que la Secretaria carga al aceptar el expediente y derivarlo a la comision.
// No se firma en el sistema. En la base solo se guarda la clave del almacen, nombre, tamano y huella (RN-12).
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
