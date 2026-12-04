using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Configuracion;

public sealed class ItemObservacion : EntidadBase<ItemObservacionId>
{
    public string Descripcion { get; private set; } = string.Empty;
    public bool Activo { get; private set; }

    private ItemObservacion()
    {
    }

    public static ItemObservacion Crear(string descripcion, bool activo = true)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
        {
            throw new ExcepcionDominio("La descripcion del item de observacion es obligatoria.");
        }

        return new ItemObservacion
        {
            Id = ItemObservacionId.Nuevo(),
            Descripcion = descripcion,
            Activo = activo,
        };
    }

    public void Desactivar() => Activo = false;
}
