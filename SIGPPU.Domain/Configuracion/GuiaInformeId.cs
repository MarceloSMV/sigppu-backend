namespace SIGPPU.Domain.Configuracion;

public readonly record struct GuiaInformeId(Guid Valor)
{
    public static GuiaInformeId Nuevo() => new(Guid.NewGuid());
}
