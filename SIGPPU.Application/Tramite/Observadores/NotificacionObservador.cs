using SIGPPU.Application.Comun.Correo;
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
// Cada aviso es un MensajeCorreo estructurado; el formato (HTML institucional) lo pone el adaptador (cambio #48).
public class NotificacionObservador(
    IConsultaUsuarios usuarios,
    IConsultaConfiguracion configuracion,
    IBandejaSalida bandeja) :
    IObservadorAntesDeConfirmar<ExpedientePresentadoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteDevueltoPorIncompletoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteDerivadoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteAsignadoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteReasignadoEvento>,
    IObservadorAntesDeConfirmar<VersionCorregidaPresentadaEvento>,
    IObservadorAntesDeConfirmar<InformeEvaluacionEmitidoEvento>,
    IObservadorAntesDeConfirmar<EvaluacionDevueltaAlDocenteEvento>,
    IObservadorAntesDeConfirmar<ExpedienteObservadoEvento>,
    IObservadorAntesDeConfirmar<ExpedienteAprobadoEvento>,
    IObservadorAntesDeConfirmar<DevolucionRegistradaEvento>,
    IObservadorAntesDeConfirmar<RecojoConstanciaNotificadoEvento>
{
    private static readonly BotonCorreo IngresarASigppu = new("Ingresar a SIGPPU", "/login");

    public Task AlOcurrirAsync(ExpedientePresentadoEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.EstudianteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Tu expediente fue presentado"),
            Titulo = "Expediente presentado",
            Parrafos =
            [
                "Recibimos tu expediente de prácticas preprofesionales. La Secretaría de la Escuela verificará que esté " +
                "completo y, si todo está en orden, lo enviará a la comisión de prácticas para su evaluación.",
                "Te avisaremos por este medio en cuanto haya novedades.",
            ],
            Datos = [new("Fecha de presentación", FormatoFecha.Corta(evento.Transicion.FechaUtc)), new("Estado", "En revisión por la Secretaría de la Escuela")],
            Botones = [new("Ver mi expediente", "/login")],
        }, cancelacion);

    public Task AlOcurrirAsync(ExpedienteDevueltoPorIncompletoEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.EstudianteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Tu expediente fue devuelto por incompleto"),
            Titulo = "Expediente devuelto por incompleto",
            Parrafos =
            [
                "La Secretaría de la Escuela revisó tu expediente de prácticas y lo devolvió porque falta información " +
                "o algún documento debe corregirse.",
            ],
            Recuadro = new("Observaciones de la Secretaría", evento.Transicion.Motivo?.Trim() ?? "Sin detalle.", EstiloRecuadro.Atencion),
            Lista =
            [
                "Ingresa a SIGPPU y revisa tu expediente.",
                "Corrige o reemplaza lo indicado.",
                "Vuelve a enviarlo a la Secretaría de la Escuela.",
            ],
            Botones = [new("Corregir mi expediente", "/login")],
        }, cancelacion);

    // Derivar (o Aceptar, que recibe y deriva) pone el expediente en manos de la comision.
    public async Task AlOcurrirAsync(ExpedienteDerivadoEvento evento, CancellationToken cancelacion)
    {
        var estudiante = await DescribirEstudianteAsync(evento.EstudianteId, cancelacion);
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is not null)
        {
            await AvisarAsync(comision.PresidenteId, () => new MensajeCorreo
            {
                Asunto = MensajeCorreo.ConAsunto("Nuevo expediente para asignar"),
                Titulo = "Nuevo expediente derivado a la comisión",
                Parrafos =
                [
                    "La Secretaría de la Escuela aceptó un expediente de prácticas y lo derivó a la comisión. " +
                    "Asígnale un docente evaluador desde tu bandeja.",
                ],
                Datos = [new("Estudiante", estudiante), new("Fecha", FormatoFecha.Corta(evento.Transicion.FechaUtc))],
                Botones = [IngresarASigppu],
            }, cancelacion);
        }

        await AvisarAsync(evento.EstudianteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Tu expediente fue aceptado"),
            Titulo = "Expediente aceptado",
            Parrafos =
            [
                "La Secretaría de la Escuela verificó que tu expediente está completo y lo envió a la comisión de " +
                "prácticas. Un docente evaluador revisará tu informe.",
                "Te avisaremos cuando la comisión termine la evaluación.",
            ],
            Recuadro = new("Estado actual", "En evaluación por la comisión de prácticas.", EstiloRecuadro.Exito),
            Botones = [new("Ver mi expediente", "/login")],
        }, cancelacion);
    }

    public async Task AlOcurrirAsync(ExpedienteAsignadoEvento evento, CancellationToken cancelacion)
    {
        var estudiante = await DescribirEstudianteAsync(evento.EstudianteId, cancelacion);
        await AvisarAsync(evento.DocenteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Se te asignó un informe para evaluar"),
            Titulo = "Nuevo informe para evaluar",
            Parrafos =
            [
                "La presidencia de la comisión de prácticas te asignó la evaluación del siguiente informe de prácticas " +
                "preprofesionales. Lo encontrarás en tu bandeja de SIGPPU.",
            ],
            Datos = [new("Estudiante", estudiante), new("Fecha de asignación", FormatoFecha.Corta(evento.Transicion.FechaUtc))],
            Botones = [new("Evaluar el informe", "/login")],
        }, cancelacion);
    }

    // Cambio #49: al docente nuevo le llega como una asignacion normal; al anterior se le avisa que ya no lo tiene.
    public async Task AlOcurrirAsync(ExpedienteReasignadoEvento evento, CancellationToken cancelacion)
    {
        var estudiante = await DescribirEstudianteAsync(evento.EstudianteId, cancelacion);
        await AvisarAsync(evento.DocenteNuevoId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Se te asignó un informe para evaluar"),
            Titulo = "Nuevo informe para evaluar",
            Parrafos =
            [
                "La presidencia de la comisión de prácticas te asignó la evaluación del siguiente informe de prácticas " +
                "preprofesionales. Lo encontrarás en tu bandeja de SIGPPU.",
            ],
            Datos = [new("Estudiante", estudiante), new("Fecha de asignación", FormatoFecha.Corta(evento.Transicion.FechaUtc))],
            Botones = [new("Evaluar el informe", "/login")],
        }, cancelacion);

        await AvisarAsync(evento.DocenteAnteriorId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Se te retiró un informe asignado"),
            Titulo = "Informe reasignado a otro docente",
            Parrafos =
            [
                "La presidencia de la comisión de prácticas reasignó a otro docente la evaluación del siguiente informe. " +
                "Ya no necesitas evaluarlo y dejará de aparecer en tu bandeja.",
            ],
            Datos = [new("Estudiante", estudiante), new("Fecha", FormatoFecha.Corta(evento.Transicion.FechaUtc))],
            Recuadro = new("Motivo de la presidencia", evento.Motivo, EstiloRecuadro.Informacion),
        }, cancelacion);
    }

    public async Task AlOcurrirAsync(VersionCorregidaPresentadaEvento evento, CancellationToken cancelacion)
    {
        var estudiante = await DescribirEstudianteAsync(evento.EstudianteId, cancelacion);
        await AvisarAsync(evento.DocenteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Versión corregida lista para evaluar"),
            Titulo = "Versión corregida para evaluar",
            Parrafos =
            [
                "El estudiante subsanó las observaciones y presentó la versión corregida de su informe. " +
                "Vuelve a ti porque evaluaste la versión anterior.",
            ],
            Datos =
            [
                new("Estudiante", estudiante),
                new("Entrega", $"N.º {evento.NumeroEntrega}"),
                new("Fecha", FormatoFecha.Corta(evento.Transicion.FechaUtc)),
            ],
            Botones = [new("Evaluar la versión corregida", "/login")],
        }, cancelacion);
    }

    public async Task AlOcurrirAsync(InformeEvaluacionEmitidoEvento evento, CancellationToken cancelacion)
    {
        var comision = await configuracion.ObtenerComisionVigenteAsync(cancelacion);
        if (comision is null)
        {
            return;
        }

        var estudiante = await DescribirEstudianteAsync(evento.EstudianteId, cancelacion);
        await AvisarAsync(comision.PresidenteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Informe de evaluación por verificar"),
            Titulo = "Informe de evaluación listo para verificar",
            Parrafos =
            [
                "El docente evaluador emitió su informe de evaluación. Verifícalo para confirmar las observaciones, " +
                "firmar la aprobación o devolverlo al docente con un motivo.",
            ],
            Datos = [new("Estudiante", estudiante), new("Fecha", FormatoFecha.Corta(evento.Transicion.FechaUtc))],
            Botones = [new("Verificar el informe", "/login")],
        }, cancelacion);
    }

    public async Task AlOcurrirAsync(EvaluacionDevueltaAlDocenteEvento evento, CancellationToken cancelacion)
    {
        var estudiante = await DescribirEstudianteAsync(evento.EstudianteId, cancelacion);
        await AvisarAsync(evento.DocenteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Tu informe de evaluación fue devuelto"),
            Titulo = "Informe de evaluación devuelto",
            Parrafos =
            [
                "La presidencia de la comisión revisó tu informe de evaluación y no estuvo conforme. " +
                "Revisa el motivo y vuelve a emitir la evaluación.",
            ],
            Datos = [new("Estudiante", estudiante)],
            Recuadro = new("Motivo de la presidencia", evento.Transicion.Motivo?.Trim() ?? "Sin detalle.", EstiloRecuadro.Atencion),
            Botones = [new("Revisar la evaluación", "/login")],
        }, cancelacion);
    }

    // El resultado de la comision lo comunica la Secretaria al estudiante (devolucion o constancia); por eso estos dos
    // hechos le avisan a ella y no al estudiante (cambio #39).
    public async Task AlOcurrirAsync(ExpedienteObservadoEvento evento, CancellationToken cancelacion)
    {
        var estudiante = await DescribirEstudianteAsync(evento.EstudianteId, cancelacion);
        await AvisarSecretariaAsync(new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Expediente observado: notificar al estudiante"),
            Titulo = "Expediente observado por la comisión",
            Saludo = "Secretaría de la Escuela",
            Parrafos =
            [
                "La comisión verificó el informe con observaciones. Registra la devolución en SIGPPU para notificar " +
                "al estudiante. Hasta entonces, el estudiante no ve el resultado.",
            ],
            Datos = [new("Estudiante", estudiante), new("Fecha", FormatoFecha.Corta(evento.Transicion.FechaUtc))],
            Recuadro = new("Acción pendiente", "Notificar la devolución al estudiante.", EstiloRecuadro.Atencion),
            Botones = [IngresarASigppu],
        }, cancelacion);
    }

    public async Task AlOcurrirAsync(ExpedienteAprobadoEvento evento, CancellationToken cancelacion)
    {
        var estudiante = await DescribirEstudianteAsync(evento.EstudianteId, cancelacion);
        await AvisarSecretariaAsync(new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Expediente aprobado: constancia por entregar"),
            Titulo = "Informe aprobado por la comisión",
            Saludo = "Secretaría de la Escuela",
            Parrafos =
            [
                "La comisión aprobó el informe: el informe de aprobación está firmado por el docente evaluador y por " +
                "el presidente de la comisión.",
                "Cuando la escuela tenga la constancia firmada, pulsa «Notificar recojo de constancia» en SIGPPU para " +
                "avisar al estudiante.",
            ],
            Datos = [new("Estudiante", estudiante), new("Fecha de aprobación", FormatoFecha.Corta(evento.Transicion.FechaUtc))],
            Recuadro = new("Acción pendiente", "Elaborar la constancia y notificar su recojo.", EstiloRecuadro.Exito),
            Botones = [IngresarASigppu],
        }, cancelacion);
    }

    public async Task AlOcurrirAsync(DevolucionRegistradaEvento evento, CancellationToken cancelacion)
    {
        var docente = evento.DocenteEvaluadorId is { } id ? (await usuarios.ObtenerAsync(id, cancelacion))?.Nombres : null;
        await AvisarAsync(evento.EstudianteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Tu informe tiene observaciones"),
            Titulo = "Informe devuelto con observaciones",
            Parrafos =
            [
                "La comisión de prácticas evaluó tu informe y encontró puntos por corregir. En SIGPPU puedes ver cada " +
                "observación con el comentario del docente evaluador y descargar su informe de observaciones, firmado " +
                "por el docente evaluador y por el presidente de la comisión.",
                "Corrige tu informe y sube la versión corregida: volverá al mismo docente evaluador.",
            ],
            // Cambio #49: el estudiante sabe quien es su docente evaluador (a quien volvera la version corregida).
            Datos = docente is null ? [] : [new DatoCorreo("Docente evaluador", docente)],
            Botones = [new("Ver las observaciones", "/login")],
        }, cancelacion);
    }

    public Task AlOcurrirAsync(RecojoConstanciaNotificadoEvento evento, CancellationToken cancelacion) =>
        AvisarAsync(evento.EstudianteId, () => new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Tu constancia está lista para recoger"),
            Titulo = "¡Tu constancia está lista!",
            Parrafos =
            [
                "Tu informe de prácticas preprofesionales fue aprobado y la constancia ya está firmada.",
                "Puedes recogerla en la Secretaría de la Escuela en su horario de atención. Con esto tu trámite queda concluido.",
            ],
            Recuadro = new("Trámite concluido", "Acércate a la Secretaría de la Escuela para recoger tu constancia.", EstiloRecuadro.Exito),
        }, cancelacion);

    private async Task<string> DescribirEstudianteAsync(UsuarioId estudianteId, CancellationToken cancelacion) =>
        EstudianteDelExpediente.Describir(await usuarios.ObtenerAsync(estudianteId, cancelacion));

    private async Task AvisarSecretariaAsync(MensajeCorreo mensaje, CancellationToken cancelacion)
    {
        foreach (var correo in await usuarios.CorreosSecretariaAsync(cancelacion))
        {
            bandeja.Encolar(correo, mensaje);
        }
    }

    // Se saluda al destinatario por su nombre (lo lee del contexto Identidad).
    private async Task AvisarAsync(
        UsuarioId destinatarioId, Func<MensajeCorreo> crear, CancellationToken cancelacion)
    {
        var destinatario = await usuarios.ObtenerAsync(destinatarioId, cancelacion);
        var mensaje = crear();
        bandeja.Encolar(destinatario?.Correo, mensaje with { Saludo = mensaje.Saludo ?? destinatario?.Nombres });
    }
}
