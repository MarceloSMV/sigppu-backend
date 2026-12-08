namespace SIGPPU.Domain.Identidad;

// RN-19 (cambio #53): politica de los codigos de verificacion del registro del practicante, en un solo lugar.
public static class PoliticaCodigoVerificacion
{
    // Cada codigo vale 5 minutos y admite 3 intentos (CodigoVerificacion).
    public static readonly TimeSpan Vigencia = TimeSpan.FromMinutes(5);

    // Tras 5 codigos generados, la cuenta se bloquea y se envia una alerta de seguridad.
    public const int LimiteGeneraciones = 5;

    // Despues de verificar el codigo, el estudiante tiene 15 minutos para crear su contrasena.
    public static readonly TimeSpan PlazoTrasVerificar = TimeSpan.FromMinutes(15);
}
