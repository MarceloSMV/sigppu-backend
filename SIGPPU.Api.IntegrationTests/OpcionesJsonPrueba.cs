using System.Text.Json;
using System.Text.Json.Serialization;

namespace SIGPPU.Api.IntegrationTests;

public static class OpcionesJsonPrueba
{
    public static readonly JsonSerializerOptions Instancia = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
    };
}
