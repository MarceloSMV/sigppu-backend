using Microsoft.Extensions.Primitives;

namespace SIGPPU.Api.Middleware;

public class CorrelacionMiddleware(RequestDelegate siguiente, ILogger<CorrelacionMiddleware> logger)
{
    public const string Encabezado = "X-Correlation-Id";
    public const string ClaveContexto = "CorrelationId";

    public async Task InvokeAsync(HttpContext contexto)
    {
        var id = contexto.Request.Headers.TryGetValue(Encabezado, out var valor) && !StringValues.IsNullOrEmpty(valor)
            ? valor.ToString()
            : Guid.NewGuid().ToString();

        contexto.Items[ClaveContexto] = id;
        contexto.Response.OnStarting(() =>
        {
            contexto.Response.Headers[Encabezado] = id;
            return Task.CompletedTask;
        });

        using (logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = id }))
        {
            await siguiente(contexto);
        }
    }
}
