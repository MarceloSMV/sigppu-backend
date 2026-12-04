namespace SIGPPU.Domain.Tramite;

public readonly record struct AsignacionId(Guid Valor)
{
    public static AsignacionId Nuevo() => new(Guid.NewGuid());
}
