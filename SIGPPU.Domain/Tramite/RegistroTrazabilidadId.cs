namespace SIGPPU.Domain.Tramite;

public readonly record struct RegistroTrazabilidadId(Guid Valor)
{
    public static RegistroTrazabilidadId Nuevo() => new(Guid.NewGuid());
}
