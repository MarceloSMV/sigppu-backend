using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SIGPPU.Application.Prerrevision.Puertos;

namespace SIGPPU.Infrastructure.Prerrevision.IA;

// Adapter: traduce el puerto IProveedorIA a la API REST de Ollama (modelo local, gratuito).
public class OllamaProveedor(IHttpClientFactory fabricaHttp, IOptions<OllamaOpciones> opciones) : IProveedorIA
{
    public const string NombreProveedor = "Ollama";
    public const string NombreClienteHttp = "ollama";

    public string Nombre => NombreProveedor;

    public async Task<string> GenerarJsonAsync(string instrucciones, string contenido, CancellationToken cancelacion = default)
    {
        var http = fabricaHttp.CreateClient(NombreClienteHttp);
        var peticion = new
        {
            model = opciones.Value.Modelo,
            stream = false,
            format = "json",
            options = new { temperature = 0.2 },
            messages = new[]
            {
                new { role = "system", content = instrucciones },
                new { role = "user", content = contenido },
            },
        };

        using var respuesta = await http.PostAsJsonAsync("api/chat", peticion, cancelacion);
        respuesta.EnsureSuccessStatusCode();

        var cuerpo = await respuesta.Content.ReadFromJsonAsync<RespuestaChat>(cancelacion);
        return cuerpo?.Message?.Content ?? string.Empty;
    }

    private sealed record RespuestaChat(MensajeChat? Message);

    private sealed record MensajeChat(string? Content);
}
