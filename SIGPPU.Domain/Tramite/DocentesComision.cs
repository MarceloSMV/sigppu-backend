using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public sealed class DocentesComision
{
    private readonly HashSet<UsuarioId> _docentes;

    public DocentesComision(IEnumerable<UsuarioId> docentes)
    {
        _docentes = [.. docentes];
    }

    public IReadOnlyCollection<UsuarioId> Docentes => _docentes;

    public bool Integra(UsuarioId docenteId) => _docentes.Contains(docenteId);

    public void ExigirIntegrante(UsuarioId docenteId, string mensaje)
    {
        if (!Integra(docenteId))
        {
            throw new ExcepcionDominio(mensaje);
        }
    }
}
