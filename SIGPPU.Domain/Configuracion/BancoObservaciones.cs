using SIGPPU.Domain.Comun;

namespace SIGPPU.Domain.Configuracion;

public class BancoObservaciones : RaizAgregado<BancoObservacionesId>
{
    private readonly List<ItemObservacion> _items = [];

    public bool Vigente { get; private set; }
    public IReadOnlyList<ItemObservacion> Items => _items;

    private BancoObservaciones()
    {
    }

    public static BancoObservaciones Registrar(IEnumerable<ItemObservacion> items)
    {
        var lista = items.ToList();
        if (lista.Count == 0)
        {
            throw new ExcepcionDominio("El banco de observaciones debe tener al menos un item.");
        }

        var banco = new BancoObservaciones
        {
            Id = BancoObservacionesId.Nuevo(),
            Vigente = true,
        };

        banco._items.AddRange(lista);
        return banco;
    }

    public void MarcarNoVigente() => Vigente = false;
}
