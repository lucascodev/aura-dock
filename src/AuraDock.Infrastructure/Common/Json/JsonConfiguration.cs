using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AuraDock.Infrastructure.Common.Json;

internal static class JsonConfiguration
{
    public static JsonSerializerOptions Options { get; } = Create(JsonIgnoreCondition.Never);

    public static JsonSerializerOptions CompactOptions { get; } = Create(JsonIgnoreCondition.WhenWritingDefault);

    private static JsonSerializerOptions Create(JsonIgnoreCondition ignoreCondition) => new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        WriteIndented = true,
        IgnoreReadOnlyProperties = true,
        DefaultIgnoreCondition = ignoreCondition,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };
}
