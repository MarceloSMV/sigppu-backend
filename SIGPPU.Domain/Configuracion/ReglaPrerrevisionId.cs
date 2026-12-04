namespace SIGPPU.Domain.Configuracion;

public readonly record struct ReglaPrerrevisionId(Guid Valor)
{
    public static ReglaPrerrevisionId Nuevo() => new(Guid.NewGuid());
}
