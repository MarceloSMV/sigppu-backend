using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Configuracion;

public sealed class PuntoEstructura : EntidadBase<PuntoEstructuraId>
{
    public string Codigo { get; private set; } = string.Empty;
    public string Titulo { get; private set; } = string.Empty;
    public int Orden { get; private set; }
    public bool Obligatorio { get; private set; }
    public RevisionIAPunto RevisionIA { get; private set; }

    private PuntoEstructura()
    {
    }

    public static PuntoEstructura Crear(
        string codigo, string titulo, int orden, bool obligatorio, RevisionIAPunto revisionIA = RevisionIAPunto.Seccion)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ExcepcionDominio("El codigo del punto de la estructura es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ExcepcionDominio("El titulo del punto de la estructura es obligatorio.");
        }

        return new PuntoEstructura
        {
            Id = PuntoEstructuraId.Nuevo(),
            Codigo = codigo,
            Titulo = titulo,
            Orden = orden,
            Obligatorio = obligatorio,
            RevisionIA = revisionIA,
        };
    }
}
