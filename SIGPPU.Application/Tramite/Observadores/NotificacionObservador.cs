using SIGPPU.Application.Comun.Eventos;
using SIGPPU.Application.Configuracion.Contratos;
using SIGPPU.Application.Identidad.Contratos;
using SIGPPU.Application.Notificaciones.Contratos;
using SIGPPU.Domain.Identidad;
using SIGPPU.Domain.Tramite.Eventos;

namespace SIGPPU.Application.Tramite.Observadores;

// Observer (RF-24): avisa por correo a quien corresponde cada hecho del tramite. Corre ANTES de confirmar: deja el
// correo en la bandeja de salida (contexto Notificaciones) dentro de la misma transaccion, asi el aviso existe si y
// solo si el hecho se guardo; el envio real lo hace despues la tarea de la bandeja, con reintentos (cambio #35).
public class NotificacionObservador(
    IConsultaUsuarios usuarios,
    IConsultaConfiguracion configuracion,
    IBandejaSalida bandeja) :
    IObservadorAntesDeConfirmar<ExpedientePresentadoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteDevueltoPorIncompletoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteDerivadoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteAsignadoEvento>,
    IObservadorAntesDeConfirmar<VersionCorregidaPresentadaEvento>,
    IObservadorAntesDeConfirmar<InformeEvaluacionEmitidoEvento>,
    IObservadorAntesDeConfirmar<EvaluacionDevueltaAlDocenteEvento>,
    IObservadorAntesDeConfirmar<ExpedienteObservadoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteAprobadoEvento>,
    IObservadorAntesDeConfirmar<DevolucionRegistradaEvento>,
    IObservadorAntesDeConfirmar<RecojoConstanciaNotificadoEvento>,
    IObservadorAntesDeConfirmar<PlazoSubsanacionVencidoEvento>
{
    public Task AlOcurrirAsync(ExpedientePresentadoEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.EstudianteId, "SIGPPU: expediente presentado",
            "Tu expediente de prácticas fue presentado y está en revisión en la Secretaría de la Escuela.", cancelacion);

    public Task AlOcurrirAsync(ExpedienteDevueltoPorIncompletoEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.EstudianteId, "SIGPPU: expediente devuelto por incompleto",
            "La Secretaría de la Escuela revisó tu expediente de prácticas y lo devolvió porque está incompleto.\n\n" +
            $"Motivo: {evento.Transicion.Motivo?.Trim()}\n\n" +
            "Ingresa al sistema, corrige o reemplaza lo indicado y vuelve a enviarlo.", cancelacion);

    // Derivar (o Aceptar, que recibe y deriva) pone el expediente en manos de la comision.
    public async Task AlOcurrirAsync(ExpedienteDerivadoEvento evento, CancellationToken cancelacion)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is not null)
        {
            await AvisarAsync(comision.PresidenteId, "SIGPPU: nuevo expediente derivado",
                $"Se derivó el expediente de {await DescribirEstudianteAsync(evento.EstudianteId, cancelacion)} " +
                "para su asignación a un docente evaluador.", cancelacion);
        }

        await AvisarAsync(evento.EstudianteId, "SIGPPU: expediente aceptado",
            "La Secretaría de la Escuela aceptó tu expediente de prácticas y lo envió a la comisión de prácticas para su evaluación.",
            cancelacion);
    }

    public async Task AlOcurrirAsync(ExpedienteAsignadoEvento evento, CancellationToken cancelacion) =>
        await AvisarAsync(evento.DocenteId, "SIGPPU: expediente asignado",
            $"Se te asignó el expediente de {await DescribirEstudianteAsync(evento.EstudianteId, cancelacion)} para su evaluación.",
            cancelacion);

    public async Task AlOcurrirAsync(VersionCorregidaPresentadaEvento evento, CancellationToken cancelacion) =>
        await AvisarAsync(evento.DocenteId, "SIGPPU: versión corregida para evaluar",
            $"{await DescribirEstudianteAsync(evento.EstudianteId, cancelacion)} presentó la versión corregida de su informe " +
            $"(entrega {evento.NumeroEntrega}). Ya puedes evaluarla en el sistema.", cancelacion);

    public async Task AlOcurrirAsync(InformeEvaluacionEmitidoEvento evento, CancellationToken cancelacion)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is not null)
        {
            await AvisarAsync(comision.PresidenteId, "SIGPPU: informe de evaluación listo para verificar",
                $"Se emitió el informe de evaluación del expediente de {await DescribirEstudianteAsync(evento.EstudianteId, cancelacion)}.",
                cancelacion);
        }
    }

    public Task AlOcurrirAsync(EvaluacionDevueltaAlDocenteEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.DocenteId, "SIGPPU: informe de evaluación devuelto",
            $"La presidencia de la comisión devolvió el informe de evaluación. Motivo: {evento.Transicion.Motivo}", cancelacion);

    // El resultado de la comision lo comunica la Secretaria al estudiante (devolucion o constancia); por eso estos dos
    // hechos le avisan a ella y no al estudiante (cambio #39).
    public async Task AlOcurrirAsync(ExpedienteObservadoEvento evento, CancellationToken cancelacion) =>
        await AvisarSecretariaAsync("SIGPPU: expediente observado, notificar al estudiante",
            $"La comisión verificó el informe de {await DescribirEstudianteAsync(evento.EstudianteId, cancelacion)} con observaciones. " +
            "Registra la devolución en el sistema para notificar al estudiante y fijar su plazo de subsanación.", cancelacion);

    public async Task AlOcurrirAsync(ExpedienteAprobadoEvento evento, CancellationToken cancelacion) =>
        await AvisarSecretariaAsync("SIGPPU: expediente aprobado, constancia por entregar",
            $"La comisión aprobó el informe de {await DescribirEstudianteAsync(evento.EstudianteId, cancelacion)}: el informe de " +
            "aprobación está firmado por el docente evaluador y el presidente. Cuando la escuela entregue la constancia firmada, " +
            "notifica al estudiante desde el sistema para que la recoja.", cancelacion);

    public Task AlOcurrirAsync(DevolucionRegistradaEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.EstudianteId, "SIGPPU: devolución con observaciones",
            $"Tu informe fue devuelto con observaciones. Fecha límite referencial para subsanar: {evento.FechaLimite:dd/MM/yyyy}.",
            cancelacion);

    public Task AlOcurrirAsync(RecojoConstanciaNotificadoEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.EstudianteId, "SIGPPU: tu constancia está lista para recoger",
            "Tu constancia de prácticas preprofesionales ya está firmada y lista. Puedes recogerla en la Secretaría de la Escuela.",
            cancelacion);

    public Task AlOcurrirAsync(PlazoSubsanacionVencidoEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.EstudianteId, "SIGPPU: plazo de subsanación vencido",
            "El plazo referencial para subsanar las observaciones de tu informe ha vencido. Comunícate con la Secretaría de la Escuela.",
            cancelacion);

    private async Task<string> DescribirEstudianteAsync(UsuarioId estudianteId, CancellationToken cancelacion) =>
        EstudianteDelExpediente.Describir(await usuarios.ObtenerAsync(estudianteId, cancelacion));

    private async Task AvisarSecretariaAsync(string asunto, string cuerpo, CancellationToken cancelacion)
    {
        foreach (var correo in await usuarios.CorreosSecretariaAsync(cancelacion))
        {
            bandeja.Encolar(correo, asunto, cuerpo);
        }
    }

    private async Task AvisarAsync(UsuarioId destinatarioId, string asunto, string cuerpo, CancellationToken cancelacion)
    {
        var destinatario = await usuarios.ObtenerAsync(destinatarioId, cancelacion);
        bandeja.Encolar(destinatario?.Correo, asunto, cuerpo);
    }
}
