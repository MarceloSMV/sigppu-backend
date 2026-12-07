using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Configuracion;

public class Comision : RaizAgregado<ComisionId>
{
    private readonly List<IntegranteComision> _integrantes = [];

    public string Periodo { get; private set; } = string.Empty;
    public bool Vigente { get; private set; }
    public IReadOnlyList<IntegranteComision> Integrantes => _integrantes;

    private Comision()
    {
    }

    public static Comision Registrar(string periodo, UsuarioId presidenteId, IEnumerable<UsuarioId> docentesIds)
    {
        if (string.IsNullOrWhiteSpace(periodo))
        {
            throw new ExcepcionDominio("El periodo es obligatorio.");
        }

        var docentes = docentesIds.Distinct().ToList();
        if (docentes.Count == 0)
        {
            throw new ExcepcionDominio("La comision debe tener al menos un docente integrante.");
        }

        var comision = new Comision
        {
            Id = ComisionId.Nuevo(),
            Periodo = periodo,
            Vigente = true,
        };

        comision._integrantes.Add(new IntegranteComision(presidenteId, EsPresidente: true));
        foreach (var docenteId in docentes.Where(id => id != presidenteId))
        {
            comision._integrantes.Add(new IntegranteComision(docenteId, EsPresidente: false));
        }

        return comision;
    }

    // Suma un docente como integrante (no presidente) de la comision vigente; si ya lo es, no hace nada.
    public void AgregarIntegrante(UsuarioId docenteId)
    {
        if (!Vigente)
        {
            throw new ExcepcionDominio("Solo se agregan integrantes a la comision vigente.");
        }

        if (_integrantes.All(i => i.UsuarioId != docenteId))
        {
            _integrantes.Add(new IntegranteComision(docenteId, EsPresidente: false));
        }
    }

    public bool EsIntegranteVigente(UsuarioId usuarioId) =>
        Vigente && _integrantes.Any(i => i.UsuarioId == usuarioId);

    public UsuarioId ObtenerPresidenteId() =>
        _integrantes.First(i => i.EsPresidente).UsuarioId;

    public void MarcarNoVigente() => Vigente = false;
}
