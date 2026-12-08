namespace SIGPPU.Domain.Tramite.Estados;

// Patron State: cada estado del expediente decide que operaciones admite y a que estado lleva cada una.
// Expediente delega en su estado actual; una operacion no admitida lanza TransicionNoPermitidaExcepcion (HTTP 409).
// Las operaciones que devuelven el mismo estado se permiten sin transicion (p. ej. editar archivos en Borrador).
public interface IEstadoExpediente
{
    EstadoExpediente Nombre { get; }

    // Expediente y presentacion (RF-07 a RF-09)
    EstadoExpediente EditarArchivos();

    EstadoExpediente SolicitarPrerrevision();

    EstadoExpediente Enviar();

    // Recepcion y derivacion (RF-13, RF-14). Aceptar devuelve el camino completo de estados (cada paso queda en trazabilidad).
    EstadoExpediente DevolverPorIncompleto();

    EstadoExpediente Recibir();

    EstadoExpediente Derivar();

    IReadOnlyList<EstadoExpediente> Aceptar();

    // Asignacion (RF-15, RF-16). Solo mientras espera asignacion se clasifica el informe con IA (cambio #29).
    bool EsperaAsignacion { get; }

    EstadoExpediente Asignar();

    // Cambio #49: retirar el expediente al docente que lo tiene pendiente y entregarlo a otro.
    EstadoExpediente Reasignar();

    // Evaluacion y verificacion (RF-17 a RF-19)
    EstadoExpediente SolicitarSugerenciaEvaluacion();

    EstadoExpediente EmitirInformeEvaluacion();

    EstadoExpediente DevolverEvaluacionAlDocente();

    EstadoExpediente ConfirmarObservaciones();

    EstadoExpediente Aprobar();

    // Observaciones y constancia (RF-20 a RF-22)
    EstadoExpediente GestionarDevolucion();

    EstadoExpediente PresentarVersionCorregida();

    EstadoExpediente NotificarRecojoConstancia();
}
