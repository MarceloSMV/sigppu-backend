namespace SIGPPU.Domain.Configuracion;

public readonly record struct ParametrosTramiteId(Guid Valor)
{
    public static ParametrosTramiteId Nuevo() => new(Guid.NewGuid());
}
