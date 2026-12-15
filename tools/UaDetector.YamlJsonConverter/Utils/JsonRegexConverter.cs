using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using UaDetector.Utilities;

namespace UaDetector.YamlJsonConverter.Utils;

internal sealed class RegexJsonConverter : JsonConverter<LazyRegex>
{
    public override LazyRegex Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        string? pattern = reader.GetString();

        if (pattern is null)
        {
            throw new JsonException("Regex pattern cannot be null");
        }

        return new LazyRegex(pattern, RegexOptions.None);
    }

    public override void Write(
        Utf8JsonWriter writer,
        LazyRegex value,
        JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(value.ToString());
    }
}
