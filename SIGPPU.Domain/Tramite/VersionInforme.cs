using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Tramite;

public sealed class VersionInforme : EntidadBase<VersionInformeId>
{
    public int Numero { get; private set; }
    public string ClaveArchivo { get; private set; } = string.Empty;
    public HuellaArchivo Huella { get; private set; } = null!;
    public long TamanoBytes { get; private set; }
    public DateTime FechaPresentacion { get; private set; }

    private VersionInforme()
    {
    }

    public static VersionInforme Crear(int numero, string claveArchivo, HuellaArchivo huella, long tamanoBytes, DateTime fechaPresentacion)
    {
        if (numero <= 0)
        {
            throw new ExcepcionDominio("El numero de version debe ser mayor que cero.");
        }

        if (string.IsNullOrWhiteSpace(claveArchivo))
        {
            throw new ExcepcionDominio("La clave del archivo es obligatoria.");
        }

        if (tamanoBytes <= 0)
        {
            throw new ExcepcionDominio("El tamano del archivo debe ser mayor que cero.");
        }

        return new VersionInforme
        {
            Id = VersionInformeId.Nuevo(),
            Numero = numero,
            ClaveArchivo = claveArchivo,
            Huella = huella,
            TamanoBytes = tamanoBytes,
            FechaPresentacion = fechaPresentacion,
        };
    }
}
