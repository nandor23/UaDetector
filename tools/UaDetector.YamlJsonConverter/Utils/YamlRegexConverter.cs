using System.Text.RegularExpressions;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace UaDetector.YamlJsonConverter.Utils;

public sealed class YamlRegexConverter : IYamlTypeConverter
{
    public bool Accepts(Type type) => type == typeof(Regex);

    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
    {
        parser.TryConsume<Scalar>(out var scalar);

        if (scalar is null)
        {
            return null;
        }

        return new Regex(UnescapeUnderscores(scalar.Value));
    }

    // PHP accepts "\_", but .NET does not. Escape sequences are matched as a whole, so that
    // an escaped backslash followed by an underscore stays unchanged.
    private static string UnescapeUnderscores(string pattern)
    {
        return Regex.Replace(pattern, @"\\.", match => match.Value == @"\_" ? "_" : match.Value);
    }

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
    {
        var regex = (Regex)value!;
        emitter.Emit(new Scalar(regex.ToString()));
    }
}
