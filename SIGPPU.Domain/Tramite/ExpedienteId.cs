namespace SIGPPU.Domain.Tramite;

public readonly record struct ExpedienteId(Guid Valor)
{
    public static ExpedienteId Nuevo() => new(Guid.NewGuid());
}
