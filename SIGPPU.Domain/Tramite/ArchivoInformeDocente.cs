using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Tramite;

// Informe propio del docente evaluador (PDF o Word) que acompana cada evaluacion: de aprobacion (cambio #45) o de
// observaciones (cambio #55); lo firman el docente y el presidente. En la base solo se guarda la clave del almacen, nombre, tamano y huella.
public sealed class ArchivoInformeDocente
{
    public string ClaveArchivo { get; private set; } = string.Empty;
    public string NombreOriginal { get; private set; } = string.Empty;
    public HuellaArchivo Huella { get; private set; } = null!;
    public long TamanoBytes { get; private set; }

    private ArchivoInformeDocente()
    {
    }

    public static ArchivoInformeDocente Crear(string claveArchivo, string nombreOriginal, HuellaArchivo huella, long tamanoBytes)
    {
        if (string.IsNullOrWhiteSpace(claveArchivo) || string.IsNullOrWhiteSpace(nombreOriginal))
        {
            throw new ExcepcionDominio("El informe del docente no es valido.");
        }

        return new ArchivoInformeDocente
        {
            ClaveArchivo = claveArchivo,
            NombreOriginal = nombreOriginal,
            Huella = huella,
            TamanoBytes = tamanoBytes,
        };
    }

    public bool EsPdf => NombreOriginal.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
}
