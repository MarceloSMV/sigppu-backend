using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Tramite;

public sealed class DocumentoExpediente : EntidadBase<DocumentoExpedienteId>
{
    public TipoDocumento Tipo { get; private set; }
    public string ClaveArchivo { get; private set; } = string.Empty;
    public HuellaArchivo Huella { get; private set; } = null!;
    public string NombreOriginal { get; private set; } = string.Empty;
    public long TamanoBytes { get; private set; }
    public DateTime FechaCarga { get; private set; }

    private DocumentoExpediente()
    {
    }

    public static DocumentoExpediente Crear(
        TipoDocumento tipo, string claveArchivo, HuellaArchivo huella, string nombreOriginal, long tamanoBytes, DateTime fechaCarga)
    {
        if (string.IsNullOrWhiteSpace(claveArchivo))
        {
            throw new ExcepcionDominio("La clave del archivo es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(nombreOriginal))
        {
            throw new ExcepcionDominio("El nombre original del archivo es obligatorio.");
        }

        if (tamanoBytes <= 0)
        {
            throw new ExcepcionDominio("El tamano del archivo debe ser mayor que cero.");
        }

        return new DocumentoExpediente
        {
            Id = DocumentoExpedienteId.Nuevo(),
            Tipo = tipo,
            ClaveArchivo = claveArchivo,
            Huella = huella,
            NombreOriginal = nombreOriginal,
            TamanoBytes = tamanoBytes,
            FechaCarga = fechaCarga,
        };
    }
}
