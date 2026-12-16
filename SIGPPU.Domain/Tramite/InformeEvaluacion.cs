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
    public ArchivoInformeDocente? InformeDocente { get; private set; }
    public IReadOnlyList<ResultadoPunto> Resultados => _resultados;

    private InformeEvaluacion()
    {
    }

    public static ResultadoEvaluacion Calificar(IReadOnlyCollection<ResultadoPunto> resultados)
    {
        if (resultados.Count == 0)
        {
            throw new ExcepcionDominio("El informe de evaluacion debe calificar al menos un punto.");
        }

        return resultados.Any(r => r.Resultado == ResultadoPuntoValor.Observado)
            ? ResultadoEvaluacion.Observado
            : ResultadoEvaluacion.Conforme;
    }

    public static void ExigirInformeDocente(ResultadoEvaluacion resultado, bool tieneInformeDocente)
    {
        if (!tieneInformeDocente)
        {
            throw new ExcepcionDominio($"Adjunta tu {NombreInformeDocente(resultado)} (PDF o Word).");
        }
    }

    public static string NombreInformeDocente(ResultadoEvaluacion resultado) =>
        resultado == ResultadoEvaluacion.Conforme ? "informe de aprobación" : "informe de observaciones";

    public static InformeEvaluacion Emitir(
        UsuarioId docenteId, IEnumerable<ResultadoPunto> resultados, ArchivoInformeDocente? informeDocente, DateTime fecha)
    {
        var lista = resultados.ToList();
        var resultado = Calificar(lista);
        ExigirInformeDocente(resultado, informeDocente is not null);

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
