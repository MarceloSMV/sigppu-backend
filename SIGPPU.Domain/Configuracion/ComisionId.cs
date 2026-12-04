namespace SIGPPU.Domain.Configuracion;

public readonly record struct ComisionId(Guid Valor)
{
    public static ComisionId Nuevo() => new(Guid.NewGuid());
}
