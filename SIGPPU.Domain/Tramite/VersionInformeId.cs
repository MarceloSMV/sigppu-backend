namespace SIGPPU.Domain.Tramite;

public readonly record struct VersionInformeId(Guid Valor)
{
    public static VersionInformeId Nuevo() => new(Guid.NewGuid());
}
