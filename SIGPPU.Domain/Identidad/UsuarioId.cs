namespace SIGPPU.Domain.Identidad;

public readonly record struct UsuarioId(Guid Valor)
{
    public static UsuarioId Nuevo() => new(Guid.NewGuid());

    public override string ToString() => Valor.ToString();
}
