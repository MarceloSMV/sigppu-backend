using SIGPPU.Application.Comun.Correo;
using SIGPPU.Application.Comun.Puertos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Tramite.Puertos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite;

namespace SIGPPU.Application.Tramite;

public record IndicadoresPanelDto(
    int Total, int EnBorrador, int AccionSecretaria, int EnComision, int EnSubsanacion, int Concluidos);

public record ConteoEstadoDto(string Estado, int Cantidad);

public record ConteoMesDto(int Anio, int Mes, int Cantidad);

public record CargaDocentePanelDto(string Docente, int EnEvaluacion, int Evaluados);

public record PendienteSecretariaDto(string Accion, int Cantidad);

public record TiemposPanelDto(int Aprobados, double? PromedioDiasHastaAprobacion, int AprobadosSinObservaciones);

public record PanelMonitoreoDto(
    DateTime GeneradoEn,
    IndicadoresPanelDto Indicadores,
    IReadOnlyList<ConteoEstadoDto> PorEstado,
    IReadOnlyList<PendienteSecretariaDto> PendientesSecretaria,
    IReadOnlyList<ConteoMesDto> PresentacionesPorMes,
    IReadOnlyList<CargaDocentePanelDto> CargaDocentes,
    TiemposPanelDto Tiempos);

// Cambio #48: panel de monitoreo de la Secretaria de la Escuela (y del presidente). Solo cifras y nombres; ningun
// archivo ni dato personal mas alla del nombre y codigo que ya muestran las bandejas.
public class PanelMonitoreoCasoUso(
    IExpedienteRepositorio expedientes,
    IConsultaUsuarios usuarios,
    IConsultaConfiguracion configuracion,
    IRelojSistema reloj)
{
    public const int MesesHistorico = 6;

    private static readonly EstadoExpediente[] EnComision =
        [EstadoExpediente.Derivado, EstadoExpediente.Asignado, EstadoExpediente.EnVerificacionPresidente];

    private static readonly EstadoExpediente[] EnEvaluacionDocente =
        [EstadoExpediente.Asignado, EstadoExpediente.EnVerificacionPresidente, EstadoExpediente.Observado];

    public async Task<PanelMonitoreoDto> EjecutarAsync(CancellationToken cancelacion = default)
    {
        var todos = await expedientes.ListarTodosAsync(cancelacion);
        var ahora = reloj.UtcAhora;

        bool Es(Expediente e, params EstadoExpediente[] estados) => estados.Contains(e.Estado);
        var porNotificar = todos.Count(e => e.Estado == EstadoExpediente.Observado && e.DevolucionPorNotificar);
        var constanciaPorNotificar = todos.Count(e => Es(e, EstadoExpediente.Aprobado));
        var porRecepcionar = todos.Count(e => Es(e, EstadoExpediente.Presentado, EstadoExpediente.Recibido));

        var indicadores = new IndicadoresPanelDto(
            todos.Count,
            todos.Count(e => Es(e, EstadoExpediente.Borrador)),
            porRecepcionar + porNotificar + constanciaPorNotificar,
            todos.Count(e => Es(e, EnComision)),
            todos.Count(e => e.Estado == EstadoExpediente.Observado && !e.DevolucionPorNotificar),
            todos.Count(e => Es(e, EstadoExpediente.Concluido)));

        var porEstado = Enum.GetValues<EstadoExpediente>()
            .Select(estado => new ConteoEstadoDto(estado.ToString(), todos.Count(e => e.Estado == estado)))
            .ToList();

        var pendientes = new List<PendienteSecretariaDto>
        {
            new("Recepcionar expedientes", porRecepcionar),
            new("Notificar devoluciones", porNotificar),
            new("Notificar recojo de constancia", constanciaPorNotificar),
        };

        return new PanelMonitoreoDto(
            ahora,
            indicadores,
            porEstado,
            pendientes,
            PresentacionesPorMes(todos, ahora),
            await CargaDocentesAsync(todos, cancelacion),
            Tiempos(todos));
    }

    private static List<ConteoMesDto> PresentacionesPorMes(IReadOnlyList<Expediente> todos, DateTime ahora)
    {
        var hoy = FormatoFecha.ALima(ahora);
        var primerMes = new DateTime(hoy.Year, hoy.Month, 1).AddMonths(-(MesesHistorico - 1));
        var fechas = todos
            .Where(e => e.FechaPresentacion is not null)
            .Select(e => FormatoFecha.ALima(e.FechaPresentacion!.Value))
            .ToList();

        return Enumerable.Range(0, MesesHistorico)
            .Select(i => primerMes.AddMonths(i))
            .Select(mes => new ConteoMesDto(mes.Year, mes.Month, fechas.Count(f => f.Year == mes.Year && f.Month == mes.Month)))
            .ToList();
    }

    // Todos los docentes de la comision vigente aparecen, aunque no tengan expedientes (carga cero).
    private async Task<List<CargaDocentePanelDto>> CargaDocentesAsync(IReadOnlyList<Expediente> todos, CancellationToken cancelacion)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        var docentes = new HashSet<UsuarioId>(comision?.DocentesIds ?? []);
        foreach (var expediente in todos)
        {
            foreach (var asignacion in expediente.Asignaciones)
            {
                docentes.Add(asignacion.DocenteId);
            }
        }

        var carga = new List<CargaDocentePanelDto>();
        foreach (var docente in docentes)
        {
            var enEvaluacion = todos.Count(e => e.DocenteAsignadoId == docente && EnEvaluacionDocente.Contains(e.Estado));
            var evaluados = todos.Count(e =>
                e.InformeAprobacion?.DocenteEvaluadorId == docente
                && e.Estado is EstadoExpediente.Aprobado or EstadoExpediente.Concluido);
            var nombre = (await usuarios.ObtenerAsync(docente, cancelacion))?.Nombres ?? "(docente no encontrado)";
            carga.Add(new CargaDocentePanelDto(nombre, enEvaluacion, evaluados));
        }

        return carga.OrderByDescending(c => c.EnEvaluacion).ThenBy(c => c.Docente).ToList();
    }

    private static TiemposPanelDto Tiempos(IReadOnlyList<Expediente> todos)
    {
        var aprobados = todos
            .Where(e => e.InformeAprobacion is not null && e.Estado is EstadoExpediente.Aprobado or EstadoExpediente.Concluido)
            .ToList();
        var duraciones = aprobados
            .Where(e => e.FechaPresentacion is not null)
            .Select(e => (e.InformeAprobacion!.FechaFirmaPresidente - e.FechaPresentacion!.Value).TotalDays)
            .ToList();
        var sinObservaciones = aprobados.Count(e => !e.InformesEvaluacion.Any(i =>
            i.Resultado == ResultadoEvaluacion.Observado && i.EstadoVerificacion == EstadoVerificacion.Aceptado));

        return new TiemposPanelDto(
            aprobados.Count,
            duraciones.Count == 0 ? null : Math.Round(duraciones.Average(), 1),
            sinObservaciones);
    }
}
