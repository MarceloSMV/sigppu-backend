using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public readonly record struct ConstanciaId(Guid Valor)
{
    public static ConstanciaId Nuevo() => new(Guid.NewGuid());
}

public sealed class Constancia : EntidadBase<ConstanciaId>
{
    public DateTime FechaAvisoRecojo { get; private set; }
    public UsuarioId AvisadaPorId { get; private set; }

    private Constancia()
    {
    }

    public static Constancia AvisarRecojo(UsuarioId avisadaPorId, DateTime fecha) => new()
    {
        Id = ConstanciaId.Nuevo(),
        FechaAvisoRecojo = fecha,
        AvisadaPorId = avisadaPorId,
    };
}
