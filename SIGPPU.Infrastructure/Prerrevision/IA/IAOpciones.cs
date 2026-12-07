namespace SIGPPU.Infrastructure.Prerrevision.IA;

public class IAOpciones
{
    public const string Seccion = "IA";

    public string Proveedor { get; set; } = ProveedorIASimulado.NombreProveedor;

    public int TiempoLimiteSegundos { get; set; } = 120;
}

public class OllamaOpciones
{
    public const string Seccion = "Ollama";

    public string UrlBase { get; set; } = "http://localhost:11434";

    public string Modelo { get; set; } = "llama3.2";
}
