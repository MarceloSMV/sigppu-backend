namespace SIGPPU.Application.Prerrevision.Contratos;

public record HallazgoIADto(string Ubicacion, string Descripcion, string Severidad);

// Propuesta para un punto de la guia. Resultado: "Correcto" u "Observado". Solo rellena el formulario del docente.
public record SugerenciaEvaluacionDto(string Resultado, string? Justificacion);

public record AreaCatalogoDto(string Codigo, string Nombre, string Descripcion);

// Propuesta de la IA tal como llega (codigos aun sin validar contra el catalogo).
public record ClasificacionAreaIADto(
    string? AreaPrincipal, string? AreaSecundaria, string? Justificacion,
    string? AreaNuevaNombre = null, string? AreaNuevaDescripcion = null);

// Fachada (patron Facade) de las capacidades de IA del sistema. Los casos de uso piden "revisar el contenido"
// sin conocer el proveedor, las instrucciones (prompt) ni el formato de la respuesta.
public interface IAsistenteIA
{
    // items: nombres de los puntos de la guia que revisa la IA (sin la caratula, RN-16).
    Task<IReadOnlyList<HallazgoIADto>> RevisarContenidoAsync(
        string textoAnonimo, IReadOnlyList<string> items, CancellationToken cancelacion = default);

    Task<SugerenciaEvaluacionDto> SugerirEvaluacionPuntoAsync(
        string puntoGuia, string textoSeccion, CancellationToken cancelacion = default);

    Task<ClasificacionAreaIADto> ClasificarAreaAsync(
        string textoAnonimo, IReadOnlyList<AreaCatalogoDto> areas, CancellationToken cancelacion = default);

    // Asistente de requisitos del login (cambio #58): responde la pregunta solo con la informacion dada (la de la base).
    Task<string?> ResponderConsultaRequisitosAsync(
        string informacion, string pregunta, CancellationToken cancelacion = default);
}
