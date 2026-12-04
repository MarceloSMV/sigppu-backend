namespace SIGPPU.Domain.Configuracion;

public readonly record struct BancoObservacionesId(Guid Valor)
{
    public static BancoObservacionesId Nuevo() => new(Guid.NewGuid());
}
