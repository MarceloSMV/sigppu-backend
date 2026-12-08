using SIGPPU.Application.Comun.Correo;

namespace SIGPPU.Application.Identidad;

// Correos de la cuenta (cambio #48): codigos, recuperacion, desbloqueo, firma y habilitacion. Los tokens viajan en la
// URL codificados (pueden tener caracteres como # o %). Ningun codigo va en el asunto: el asunto se escribe en el log (RN-16).
internal static class CorreosIdentidad
{
    private const string NotaSeguridad =
        "Si no solicitaste este código, ignora este mensaje: nadie puede usarlo sin acceso a tu correo. " +
        "Nunca compartas tus códigos con otra persona, ni siquiera con personal de la escuela.";

    public static MensajeCorreo CodigoVerificacion(string codigo, int minutos, string motivo) => new()
    {
        Asunto = MensajeCorreo.ConAsunto("Tu código de verificación"),
        Titulo = "Código de verificación",
        Parrafos = [motivo, "Ingresa este código en la pantalla de registro de SIGPPU para continuar:"],
        Codigo = codigo,
        NotaCodigo = $"Vence en {minutos} minutos",
        Nota = NotaSeguridad,
    };

    public static MensajeCorreo CodigoFirma(string? nombre, string codigo, string proposito, int minutos) => new()
    {
        Asunto = MensajeCorreo.ConAsunto("Tu código de firma"),
        Titulo = "Código de firma",
        Saludo = nombre,
        Parrafos = [$"Solicitaste un código para {proposito}. Ingrésalo en SIGPPU para confirmar tu firma:"],
        Codigo = codigo,
        NotaCodigo = $"Vence en {minutos} minutos",
        Nota = "Si no lo solicitaste, ignora este mensaje: sin el código no se firma nada.",
    };

    public static MensajeCorreo Recuperacion(string token) => new()
    {
        Asunto = MensajeCorreo.ConAsunto("Restablece tu contraseña"),
        Titulo = "Recuperación de contraseña",
        Parrafos =
        [
            "Recibimos una solicitud para restablecer la contraseña de tu cuenta de SIGPPU.",
            "Copia el siguiente código y pégalo en la pantalla «Recuperar contraseña», junto con tu nueva contraseña:",
        ],
        Codigo = token,
        NotaCodigo = "Válido por una hora y para un solo uso",
        Botones = [new("Ir a Recuperar contraseña", "/recuperar")],
        Nota = "Si no pediste cambiar tu contraseña, ignora este mensaje: tu contraseña actual sigue funcionando.",
    };

    public static MensajeCorreo AlertaAcceso(string token)
    {
        var parametro = Uri.EscapeDataString(token);
        return new MensajeCorreo
        {
            Asunto = MensajeCorreo.ConAsunto("Alguien está intentando acceder a tu cuenta"),
            Titulo = "Alerta de seguridad",
            Parrafos =
            [
                "Se agotaron todos los códigos de verificación de tu registro en SIGPPU y, por seguridad, tu cuenta " +
                "quedó bloqueada.",
                "¿Fuiste tú quien lo intentó?",
            ],
            Recuadro = new(
                "Cuenta bloqueada",
                "Si fuiste tú, la reactivamos y te enviamos un código nuevo. Si no fuiste tú, la cuenta seguirá " +
                "bloqueada y te enviaremos un enlace para desbloquearla cuando quieras.",
                EstiloRecuadro.Atencion),
            Botones =
            [
                new("Sí, fui yo", $"/api/identidad/verificaciones/confirmar-acceso?token={parametro}&respuesta=si"),
                new("No fui yo", $"/api/identidad/verificaciones/confirmar-acceso?token={parametro}&respuesta=no", Secundario: true),
            ],
        };
    }

    public static MensajeCorreo Desbloqueo(string token) => new()
    {
        Asunto = MensajeCorreo.ConAsunto("Desbloquea tu cuenta"),
        Titulo = "Tu cuenta sigue bloqueada",
        Parrafos =
        [
            "Indicaste que no fuiste tú quien intentó acceder, así que mantuvimos tu cuenta bloqueada por seguridad.",
            "Cuando quieras volver a usarla, pulsa el botón: la desbloquearemos y te enviaremos un código nuevo.",
        ],
        Botones = [new("Desbloquear mi cuenta", $"/api/identidad/cuentas/desbloquear?token={Uri.EscapeDataString(token)}")],
        Nota = "El enlace sirve una sola vez.",
    };

    public static MensajeCorreo Habilitacion(string nombres, string codigo) => new()
    {
        Asunto = MensajeCorreo.ConAsunto("Tu trámite de prácticas fue habilitado"),
        Titulo = "Trámite habilitado",
        Saludo = nombres,
        Parrafos =
        [
            "La Secretaría de la Escuela recibió tu FUTD y habilitó tu trámite de prácticas preprofesionales en SIGPPU.",
            "Para empezar, crea tu cuenta:",
        ],
        Lista =
        [
            "Ingresa a SIGPPU y elige «Registrarse».",
            $"Escribe tu código de estudiante ({codigo}).",
            "Te enviaremos a este correo un código de verificación para que crees tu contraseña.",
        ],
        Datos = [new("Código de estudiante", codigo)],
        Botones = [new("Registrarme en SIGPPU", "/registrarse")],
    };
}
