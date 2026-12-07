using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

// Objeto de valor: los docentes evaluadores que integran la comision vigente, vistos desde el Tramite.
// El contexto Configuracion es el duenio de la comision; Aplicacion la traduce a este valor (solo identificadores)
// para que el agregado Expediente haga cumplir RN-07, RN-08 y RN-14 sin depender de otro contexto.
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
