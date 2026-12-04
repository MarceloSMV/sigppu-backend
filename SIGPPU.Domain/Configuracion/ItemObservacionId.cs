namespace SIGPPU.Domain.Configuracion;

public readonly record struct ItemObservacionId(Guid Valor)
{
    public static ItemObservacionId Nuevo() => new(Guid.NewGuid());
}
