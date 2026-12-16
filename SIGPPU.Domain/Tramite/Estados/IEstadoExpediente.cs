namespace SIGPPU.Domain.Tramite.Estados;

// Patron State: cada estado del expediente decide que operaciones admite y a que estado lleva cada una.
// Expediente delega en su estado actual; una operacion no admitida lanza TransicionNoPermitidaExcepcion (HTTP 409).
// Las operaciones que devuelven el mismo estado se permiten sin transicion (p. ej. editar archivos en Borrador).
public interface IEstadoExpediente
{
    EstadoExpediente Nombre { get; }

    EstadoExpediente EditarArchivos();

    EstadoExpediente SolicitarPrerrevision();

    EstadoExpediente Enviar();

    EstadoExpediente DevolverPorIncompleto();

    EstadoExpediente Recibir();


    IReadOnlyList<EstadoExpediente> Aceptar();

    bool EsperaAsignacion { get; }

    EstadoExpediente Asignar();

    EstadoExpediente Reasignar();

    EstadoExpediente SolicitarSugerenciaEvaluacion();

    EstadoExpediente EmitirInformeEvaluacion();

    EstadoExpediente DevolverEvaluacionAlDocente();

    EstadoExpediente ConfirmarObservaciones();

    EstadoExpediente Aprobar();

    EstadoExpediente GestionarDevolucion();

    EstadoExpediente PresentarVersionCorregida();

    EstadoExpediente NotificarRecojoConstancia();
}
