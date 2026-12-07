using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public readonly record struct BorradorEvaluacionId(Guid Valor)
{
    public static BorradorEvaluacionId Nuevo() => new(Guid.NewGuid());
}

public readonly record struct PuntoBorradorId(Guid Valor)
{
    public static PuntoBorradorId Nuevo() => new(Guid.NewGuid());
}

// Respuesta a medias de un punto: puede no tener resultado todavia ni cumplir RN-09 (eso se exige al emitir).
public sealed class PuntoBorrador : EntidadBase<PuntoBorradorId>
{
    public PuntoEstructuraId PuntoEstructuraId { get; private set; }
    public ResultadoPuntoValor? Resultado { get; private set; }
    public string? Justificacion { get; private set; }
    public bool AsistidoPorIA { get; private set; }

    private PuntoBorrador()
    {
    }

    public static PuntoBorrador Crear(
        PuntoEstructuraId puntoId, ResultadoPuntoValor? resultado, string? justificacion, bool asistidoPorIA) =>
        new()
        {
            Id = PuntoBorradorId.Nuevo(),
            PuntoEstructuraId = puntoId,
            Resultado = resultado,
            Justificacion = string.IsNullOrWhiteSpace(justificacion) ? null : justificacion,
            AsistidoPorIA = asistidoPorIA,
        };
}

// Progreso guardado de la evaluacion de un docente sobre un expediente (cambio #42). No es el informe de evaluacion:
// no cambia el estado del tramite ni lo ve nadie mas; desaparece al emitir el informe. Uno por docente y expediente.
public sealed class BorradorEvaluacion : RaizAgregado<BorradorEvaluacionId>
{
    private readonly List<PuntoBorrador> _puntos = [];

    public ExpedienteId ExpedienteId { get; private set; }
    public UsuarioId DocenteId { get; private set; }
    public DateTime FechaActualizacion { get; private set; }
    public IReadOnlyList<PuntoBorrador> Puntos => _puntos;

    private BorradorEvaluacion()
    {
    }

    public static BorradorEvaluacion Crear(ExpedienteId expedienteId, UsuarioId docenteId, IEnumerable<PuntoBorrador> puntos, DateTime ahoraUtc)
    {
        var borrador = new BorradorEvaluacion
        {
            Id = BorradorEvaluacionId.Nuevo(),
            ExpedienteId = expedienteId,
            DocenteId = docenteId,
        };
        borrador.Actualizar(puntos, ahoraUtc);
        return borrador;
    }

    public void Actualizar(IEnumerable<PuntoBorrador> puntos, DateTime ahoraUtc)
    {
        var lista = puntos.ToList();
        if (lista.Select(p => p.PuntoEstructuraId).Distinct().Count() != lista.Count)
        {
            throw new ExcepcionDominio("El progreso tiene puntos repetidos.");
        }

        _puntos.Clear();
        _puntos.AddRange(lista);
        FechaActualizacion = ahoraUtc;
    }
}
