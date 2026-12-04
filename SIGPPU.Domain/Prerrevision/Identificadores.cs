namespace SIGPPU.Domain.Prerrevision;

public readonly record struct PrerrevisionId(Guid Valor)
{
    public static PrerrevisionId Nuevo() => new(Guid.NewGuid());
}

public readonly record struct IncumplimientoId(Guid Valor)
{
    public static IncumplimientoId Nuevo() => new(Guid.NewGuid());
}
