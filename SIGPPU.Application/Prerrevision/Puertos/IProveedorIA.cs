namespace SIGPPU.Application.Prerrevision.Puertos;

// Puerto de bajo nivel hacia un modelo de lenguaje (patron Adapter): cada proveedor (Ollama, simulado u otro futuro)
// solo sabe enviar instrucciones + contenido y devolver la respuesta en JSON. El conocimiento del negocio
// (que se le pide y como se interpreta) vive en la fachada AsistenteIAFachada, no en los proveedores.
public interface IProveedorIA
{
    string Nombre { get; }

    Task<string> GenerarJsonAsync(string instrucciones, string contenido, CancellationToken cancelacion = default);
}
