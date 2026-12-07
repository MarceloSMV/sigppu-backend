namespace SIGPPU.Domain.Identidad;

public enum EstadoCuenta
{
    // La Secretaria habilito el tramite tras recibir el FUTD; el estudiante aun no se registra ni tiene contrasena
    // (cambio #46). No puede iniciar sesion.
    Habilitada,
    PendienteVerificacion,
    Activa,
    Bloqueada,
}
