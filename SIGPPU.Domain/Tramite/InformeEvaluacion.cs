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
    public string? Justificacion { get; private set; }
    public bool AsistidoPorIA { get; private set; }

    private ResultadoPunto()
    {
    }

    // RN-09 (cambio #43): toda observacion indica el punto y el comentario del evaluador; ya no hay banco de items.
    public static ResultadoPunto Crear(
        PuntoEstructuraId puntoId, ResultadoPuntoValor resultado, string? justificacion, bool asistidoPorIA = false)
    {
        if (resultado == ResultadoPuntoValor.Observado && string.IsNullOrWhiteSpace(justificacion))
        {
            throw new ExcepcionDominio("Un punto observado requiere el comentario del evaluador (RN-09).");
        }

        return new ResultadoPunto
        {
            Id = ResultadoPuntoId.Nuevo(),
            PuntoEstructuraId = puntoId,
            Resultado = resultado,
            Justificacion = resultado == ResultadoPuntoValor.Observado ? justificacion!.Trim() : null,
            AsistidoPorIA = asistidoPorIA,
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
    // Solo en una evaluacion conforme: el informe de aprobacion del docente, firmado con su codigo (cambio #45).
    public ArchivoInformeDocente? InformeDocente { get; private set; }
    public IReadOnlyList<ResultadoPunto> Resultados => _resultados;

    private InformeEvaluacion()
    {
    }

    // Si algun punto esta observado, el informe vuelve al estudiante y no lleva archivo. Si todos estan correctos, el
    // docente adjunta su informe de aprobacion (cambio #45).
    public static InformeEvaluacion Emitir(
        UsuarioId docenteId, IEnumerable<ResultadoPunto> resultados, ArchivoInformeDocente? informeDocente, DateTime fecha)
    {
        var lista = resultados.ToList();
        if (lista.Count == 0)
        {
            throw new ExcepcionDominio("El informe de evaluacion debe calificar al menos un punto.");
        }

        var resultado = lista.Any(r => r.Resultado == ResultadoPuntoValor.Observado)
            ? ResultadoEvaluacion.Observado
            : ResultadoEvaluacion.Conforme;

        if (resultado == ResultadoEvaluacion.Conforme && informeDocente is null)
        {
            throw new ExcepcionDominio("Todos los puntos están correctos: adjunta tu informe de aprobación (PDF o Word).");
        }

        if (resultado == ResultadoEvaluacion.Observado && informeDocente is not null)
        {
            throw new ExcepcionDominio("El informe de aprobación solo se adjunta cuando todos los puntos están correctos.");
        }

        var informe = new InformeEvaluacion
        {
            Id = InformeEvaluacionId.Nuevo(),
            DocenteId = docenteId,
            Resultado = resultado,
            FechaEmision = fecha,
            EstadoVerificacion = EstadoVerificacion.Pendiente,
            InformeDocente = informeDocente,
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
