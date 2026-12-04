using System.Text;
using System.Text.Json;
using SIGPPU.Application.Prerrevision.Puertos;

namespace SIGPPU.Infrastructure.Prerrevision;

public class GeminiOpciones
{
    public const string Seccion = "Gemini";

    public string ApiKey { get; set; } = string.Empty;

    public string Modelo { get; set; } = "gemini-2.5-flash";
}

public class GeminiAdaptador(HttpClient http) : IServicioIA
{
    public async Task<IReadOnlyList<HallazgoIADto>> AnalizarAsync(string textoAnonimo, CancellationToken cancelacion = default)
    {
        var cuerpoPeticion = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = "Eres un revisor de informes academicos. Devuelve unicamente un arreglo JSON " +
                                "[{\"ubicacion\":string,\"descripcion\":string,\"severidad\":\"Error|Advertencia|Sugerencia\"}] " +
                                "evaluando coherencia entre conclusiones y objetivos, redaccion en tercera persona, " +
                                "y que las referencias sean de los ultimos 5 anios. Texto del informe:\n\n" + textoAnonimo,
                        },
                    },
                },
            },
        };

        using var contenido = new StringContent(JsonSerializer.Serialize(cuerpoPeticion), Encoding.UTF8, "application/json");
        using var respuesta = await http.PostAsync(string.Empty, contenido, cancelacion);
        respuesta.EnsureSuccessStatusCode();

        var cuerpoRespuesta = await respuesta.Content.ReadAsStringAsync(cancelacion);
        var texto = ExtraerTextoGenerado(cuerpoRespuesta);
        return JsonSerializer.Deserialize<IReadOnlyList<HallazgoIADto>>(texto) ?? [];
    }

    private static string ExtraerTextoGenerado(string cuerpoRespuestaJson)
    {
        using var documento = JsonDocument.Parse(cuerpoRespuestaJson);
        var texto = documento.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "[]";

        var inicio = texto.IndexOf('[');
        var fin = texto.LastIndexOf(']');
        return inicio >= 0 && fin >= inicio ? texto[inicio..(fin + 1)] : "[]";
    }
}
