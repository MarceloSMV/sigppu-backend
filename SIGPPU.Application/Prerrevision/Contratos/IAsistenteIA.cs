namespace SIGPPU.Application.Prerrevision.Contratos;

public record HallazgoIADto(string Ubicacion, string Descripcion, string Severidad);

public record SugerenciaEvaluacionDto(string Resultado, string? Justificacion);

public record AreaCatalogoDto(string Codigo, string Nombre, string Descripcion);

public record ClasificacionAreaIADto(
    string? AreaPrincipal, string? AreaSecundaria, string? Justificacion,
    string? AreaNuevaNombre = null, string? AreaNuevaDescripcion = null);

// Fachada (patron Facade) de las capacidades de IA del sistema. Los casos de uso piden "revisar el contenido"
// sin conocer el proveedor, las instrucciones (prompt) ni el formato de la respuesta.
public interface IAsistenteIA
{
    Task<IReadOnlyList<HallazgoIADto>> RevisarContenidoAsync(
        string textoAnonimo, IReadOnlyList<string> items, CancellationToken cancelacion = default);

    Task<SugerenciaEvaluacionDto> SugerirEvaluacionPuntoAsync(
        string puntoGuia, string textoSeccion, CancellationToken cancelacion = default);

    Task<ClasificacionAreaIADto> ClasificarAreaAsync(
        string textoAnonimo, IReadOnlyList<AreaCatalogoDto> areas, CancellationToken cancelacion = default);

    Task<string?> ResponderConsultaRequisitosAsync(
        string informacion, string pregunta, CancellationToken cancelacion = default);
}
