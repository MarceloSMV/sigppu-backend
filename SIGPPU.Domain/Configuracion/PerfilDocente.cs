using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Configuracion;

public readonly record struct PerfilDocenteId(Guid Valor)
{
    public static PerfilDocenteId Nuevo() => new(Guid.NewGuid());
}

// Areas de especializacion de un docente (una o varias, codigos del catalogo). Vive en Configuracion porque es un
// dato de la comision que mantiene Secretaria, no de la cuenta del usuario (Identidad).
public class PerfilDocente : RaizAgregado<PerfilDocenteId>
{
    private List<string> _areas = [];

    public UsuarioId DocenteId { get; private set; }
    public IReadOnlyList<string> Areas => _areas;

    private PerfilDocente()
    {
    }

    public static PerfilDocente Crear(UsuarioId docenteId) =>
        new() { Id = PerfilDocenteId.Nuevo(), DocenteId = docenteId };

    public void DefinirAreas(IEnumerable<string> codigos)
    {
        // Se reasigna la lista (no se modifica en el sitio) para que EF detecte el cambio de la columna text[].
        _areas = codigos
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(AreaEspecializacion.NormalizarCodigo)
            .Distinct()
            .ToList();
    }
}
