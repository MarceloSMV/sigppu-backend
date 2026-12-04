using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public readonly record struct ConstanciaId(Guid Valor)
{
    public static ConstanciaId Nuevo() => new(Guid.NewGuid());
}

public sealed class Constancia : EntidadBase<ConstanciaId>
{
    public string Numero { get; private set; } = string.Empty;
    public DateTime FechaEmision { get; private set; }
    public UsuarioId EmitidaPorId { get; private set; }

    private Constancia()
    {
    }

    public static Constancia Emitir(string numero, UsuarioId emitidaPorId, DateTime fecha)
    {
        if (string.IsNullOrWhiteSpace(numero))
        {
            throw new ExcepcionDominio("El numero de la constancia es obligatorio.");
        }

        return new Constancia
        {
            Id = ConstanciaId.Nuevo(),
            Numero = numero,
            FechaEmision = fecha,
            EmitidaPorId = emitidaPorId,
        };
    }
}
