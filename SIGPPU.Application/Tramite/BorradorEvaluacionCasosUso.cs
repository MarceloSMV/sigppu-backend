using SIGPPU.Application.Comun.Excepciones;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Comun;
using SIGPPU.Domain.Configuracion;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

// Resultado null: el docente aun no eligio Correcto ni Observado en ese punto.
public record PuntoBorradorDto(Guid PuntoEstructuraId, ResultadoPuntoValor? Resultado, string? Justificacion, bool AsistidoPorIA);

public record GuardarBorradorEvaluacionPeticion(IReadOnlyList<PuntoBorradorDto> Puntos);

public record BorradorEvaluacionDto(DateTime FechaActualizacion, IReadOnlyList<PuntoBorradorDto> Puntos);

// Guardar progreso de la evaluacion (cambio #42): solo el docente asignado y mientras el expediente esta Asignado.
public class BorradorEvaluacionCasosUso(
    IExpedienteRepositorio expedientes,
    IBorradorEvaluacionRepositorio borradores,
    IUsuarioActual usuarioActual,
    IRelojSistema reloj)
{
    public async Task<BorradorEvaluacionDto?> ObtenerAsync(ExpedienteId expedienteId, CancellationToken cancelacion = default)
    {
        await ExpedienteDelDocenteAsync(expedienteId, cancelacion);
        var borrador = await borradores.BuscarAsync(expedienteId, usuarioActual.Id, cancelacion);
        return borrador is null ? null : ADto(borrador);
    }

    public async Task<BorradorEvaluacionDto> GuardarAsync(
        ExpedienteId expedienteId, GuardarBorradorEvaluacionPeticion peticion, CancellationToken cancelacion = default)
    {
        var expediente = await ExpedienteDelDocenteAsync(expedienteId, cancelacion);
        if (expediente.Estado != EstadoExpediente.Asignado)
        {
            throw new ExcepcionDominio("Solo se guarda el progreso mientras el expediente espera tu evaluación.");
        }

        var puntos = peticion.Puntos.Select(p => PuntoBorrador.Crear(
            new PuntoEstructuraId(p.PuntoEstructuraId),
            p.Resultado,
            p.Justificacion,
            p.AsistidoPorIA));

        var borrador = await borradores.BuscarAsync(expedienteId, usuarioActual.Id, cancelacion);
        if (borrador is null)
        {
            borrador = BorradorEvaluacion.Crear(expedienteId, usuarioActual.Id, puntos, reloj.UtcAhora);
            borradores.Agregar(borrador);
        }
        else
        {
            borrador.Actualizar(puntos, reloj.UtcAhora);
        }

        await borradores.GuardarCambiosAsync(cancelacion);
        return ADto(borrador);
    }

    private async Task<Expediente> ExpedienteDelDocenteAsync(ExpedienteId expedienteId, CancellationToken cancelacion)
    {
        var expediente = await expedientes.BuscarPorIdAsync(expedienteId, cancelacion);
        return expediente is not null && expediente.DocenteAsignadoId == usuarioActual.Id
            ? expediente
            : throw new ExcepcionRecursoNoEncontrado("El expediente no existe.");
    }

    private static BorradorEvaluacionDto ADto(BorradorEvaluacion borrador) => new(
        borrador.FechaActualizacion,
        borrador.Puntos
            .Select(p => new PuntoBorradorDto(p.PuntoEstructuraId.Valor, p.Resultado, p.Justificacion, p.AsistidoPorIA))
            .ToList());
}
