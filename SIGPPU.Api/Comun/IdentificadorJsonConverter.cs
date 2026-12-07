using System.Text.Json;
using System.Text.Json.Serialization;

namespace SIGPPU.Api.Comun;

// Los identificadores del dominio son record struct con un unico Guid (p. ej. PuntoEstructuraId(Guid Valor)).
// En JSON viajan como texto plano ("3f2a...") y no como {"valor":"3f2a..."}, que el frontend no sabe leer.
public sealed class IdentificadorJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type tipo) =>
        tipo is { IsValueType: true, IsPrimitive: false, IsEnum: false }
        && tipo.Namespace?.StartsWith("SIGPPU.Domain", StringComparison.Ordinal) == true
        && tipo.GetProperty("Valor")?.PropertyType == typeof(Guid)
        && tipo.GetConstructor([typeof(Guid)]) is not null;

    public override JsonConverter CreateConverter(Type tipo, JsonSerializerOptions opciones) =>
        (JsonConverter)Activator.CreateInstance(typeof(IdentificadorJsonConverter<>).MakeGenericType(tipo))!;

    private sealed class IdentificadorJsonConverter<T> : JsonConverter<T>
        where T : struct
    {
        private static readonly Func<T, Guid> LeerValor =
            identificador => (Guid)typeof(T).GetProperty("Valor")!.GetValue(identificador)!;

        public override T Read(ref Utf8JsonReader lector, Type tipo, JsonSerializerOptions opciones) =>
            (T)Activator.CreateInstance(typeof(T), lector.GetGuid())!;

        public override void Write(Utf8JsonWriter escritor, T valor, JsonSerializerOptions opciones) =>
            escritor.WriteStringValue(LeerValor(valor));
    }
}
