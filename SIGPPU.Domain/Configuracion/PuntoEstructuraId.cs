namespace SIGPPU.Domain.Configuracion;

public readonly record struct PuntoEstructuraId(Guid Valor)
{
    public static PuntoEstructuraId Nuevo() => new(Guid.NewGuid());
}
