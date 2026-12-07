using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public readonly record struct ConstanciaId(Guid Valor)
{
    public static ConstanciaId Nuevo() => new(Guid.NewGuid());
}

// Cambio #45: la constancia la elabora y firma la escuela en papel; el sistema no la genera ni la guarda. Solo registra
// cuando la Secretaria avisa al estudiante que ya puede recogerla.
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
