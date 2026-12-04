using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Identidad;

namespace SIGPPU.Domain.Tramite;

public enum ResultadoEvaluacion
{
    Conforme,
    Observado,
}

public enum ResultadoPuntoValor
{
    Correcto,
    Observado,
}

public enum EstadoVerificacion
{
    Pendiente,
    Aceptado,
    Devuelto,
}

public readonly record struct ResultadoPuntoId(Guid Valor)
{
    public static ResultadoPuntoId Nuevo() => new(Guid.NewGuid());
}

public sealed class ResultadoPunto : EntidadBase<ResultadoPuntoId>
{
    public PuntoEstructuraId PuntoEstructuraId { get; private set; }
    public ResultadoPuntoValor Resultado { get; private set; }
    public ItemObservacionId? ItemObservacionId { get; private set; }
    public string? Justificacion { get; private set; }

    private ResultadoPunto()
    {
    }

    public static ResultadoPunto Crear(PuntoEstructuraId puntoId, ResultadoPuntoValor resultado, ItemObservacionId? itemId, string? justificacion)
    {
        if (resultado == ResultadoPuntoValor.Observado)
        {
            if (itemId is null)
            {
                throw new ExcepcionDominio("Un punto observado requiere un item del banco (RN-09).");
            }

            if (string.IsNullOrWhiteSpace(justificacion))
            {
                throw new ExcepcionDominio("Un punto observado requiere justificacion (RN-09).");
            }
        }

        return new ResultadoPunto
        {
            Id = ResultadoPuntoId.Nuevo(),
            PuntoEstructuraId = puntoId,
            Resultado = resultado,
            ItemObservacionId = itemId,
            Justificacion = justificacion,
        };
    }
}

public readonly record struct InformeEvaluacionId(Guid Valor)
{
    public static InformeEvaluacionId Nuevo() => new(Guid.NewGuid());
}

public sealed class InformeEvaluacion : EntidadBase<InformeEvaluacionId>
{
    private readonly List<ResultadoPunto> _resultados = [];

    public UsuarioId DocenteId { get; private set; }
    public ResultadoEvaluacion Resultado { get; private set; }
    public DateTime FechaEmision { get; private set; }
    public EstadoVerificacion EstadoVerificacion { get; private set; }
    public string? MotivoDevolucion { get; private set; }
    public DateTime? FechaVerificacion { get; private set; }
    public IReadOnlyList<ResultadoPunto> Resultados => _resultados;

    private InformeEvaluacion()
    {
    }

    public static InformeEvaluacion Emitir(UsuarioId docenteId, IEnumerable<ResultadoPunto> resultados, DateTime fecha)
    {
        var lista = resultados.ToList();
        if (lista.Count == 0)
        {
            throw new ExcepcionDominio("El informe de evaluacion debe calificar al menos un punto.");
        }

        var resultado = lista.Any(r => r.Resultado == ResultadoPuntoValor.Observado)
            ? ResultadoEvaluacion.Observado
            : ResultadoEvaluacion.Conforme;

        var informe = new InformeEvaluacion
        {
            Id = InformeEvaluacionId.Nuevo(),
            DocenteId = docenteId,
            Resultado = resultado,
            FechaEmision = fecha,
            EstadoVerificacion = EstadoVerificacion.Pendiente,
        };

        informe._resultados.AddRange(lista);
        return informe;
    }

    public void MarcarAceptado(DateTime fecha)
    {
        EstadoVerificacion = EstadoVerificacion.Aceptado;
        FechaVerificacion = fecha;
    }

    public void MarcarDevuelto(string motivo, DateTime fecha)
    {
        EstadoVerificacion = EstadoVerificacion.Devuelto;
        MotivoDevolucion = motivo;
        FechaVerificacion = fecha;
    }
}
