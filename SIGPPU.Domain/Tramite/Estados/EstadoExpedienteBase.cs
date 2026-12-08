namespace SIGPPU.Domain.Tramite.Estados;

// Por defecto ninguna operacion esta permitida: cada estado concreto sobrescribe solo las que admite.
public abstract class EstadoExpedienteBase : IEstadoExpediente
{
    public abstract EstadoExpediente Nombre { get; }

    public virtual bool EsperaAsignacion => false;

    public virtual EstadoExpediente EditarArchivos() => NoPermitida("modificar los archivos");

    public virtual EstadoExpediente SolicitarPrerrevision() => NoPermitida("pedir la prerrevisión del informe");

    public virtual EstadoExpediente Enviar() => NoPermitida("enviar el expediente");

    public virtual EstadoExpediente DevolverPorIncompleto() => NoPermitida("devolver el expediente por incompleto");

    public virtual EstadoExpediente Recibir() => NoPermitida("recibir el expediente");

    public virtual EstadoExpediente Derivar() => NoPermitida("derivar el expediente");

    public virtual IReadOnlyList<EstadoExpediente> Aceptar() => [NoPermitida("aceptar el expediente")];

    public virtual EstadoExpediente Asignar() => NoPermitida("asignar un docente");

    public virtual EstadoExpediente Reasignar() => NoPermitida("reasignar el docente evaluador");

    public virtual EstadoExpediente SolicitarSugerenciaEvaluacion() => NoPermitida("pedir una sugerencia de evaluación a la IA");

    public virtual EstadoExpediente EmitirInformeEvaluacion() => NoPermitida("emitir el informe de evaluación");

    public virtual EstadoExpediente DevolverEvaluacionAlDocente() => NoPermitida("devolver la evaluación al docente");

    public virtual EstadoExpediente ConfirmarObservaciones() => NoPermitida("confirmar las observaciones");

    public virtual EstadoExpediente Aprobar() => NoPermitida("aprobar el informe");

    public virtual EstadoExpediente GestionarDevolucion() => NoPermitida("registrar la devolución con observaciones");

    public virtual EstadoExpediente PresentarVersionCorregida() => NoPermitida("presentar una versión corregida");

    public virtual EstadoExpediente NotificarRecojoConstancia() => NoPermitida("notificar el recojo de la constancia");

    private EstadoExpediente NoPermitida(string operacion) => throw new TransicionNoPermitidaExcepcion(Nombre, operacion);
}
