namespace SIGPPU.Domain.Comun;

// Como revisa la IA un punto de la guia (cambio #56). Lo usan Configuracion (la guia lo define), Tramite (sugerencia
// por punto y comentarios en el Word) y Prerrevision (sugerencias al estudiante), por eso vive en Comun.
public enum RevisionIAPunto
{
    // Se ubica en el informe la seccion con el titulo del punto y la IA lee solo esa seccion.
    Seccion,

    // Aspectos generales: la IA lee el informe completo anonimizado (sin la caratula).
    DocumentoCompleto,

    // La caratula tiene datos personales: nunca va a la IA (RN-16); la evalua solo el docente.
    Caratula,
}
