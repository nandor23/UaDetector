using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using UaDetector.Abstractions.Enums;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Devices;

internal sealed partial class HbbTvParser : DeviceParserBase
{
    [RegexSource("Resources/Devices/televisions.json")]
    private static partial IReadOnlyList<Device> Televisions { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    internal static readonly Regex HbbTvRegex;

    static HbbTvParser()
    {
        HbbTvRegex = RegexBuilder.BuildRegex(@"(?:HbbTV|SmartTvA)/([1-9](?:\.[0-9]){1,2})");
    }

    public override bool TryParse(
        string userAgent,
        string restoredUserAgent,
        [NotNullWhen(true)] out DeviceInfoInternal? result
    )
    {
        if (HbbTvRegex.IsMatch(userAgent))
        {
            if (!TryParse(restoredUserAgent, Televisions, Chunks, out result))
            {
                result = new DeviceInfoInternal
                {
                    Type = DeviceType.Television,
                    Brand = null,
                    Model = null,
                };
            }
        }
        else
        {
            result = null;
        }

        return result is not null;
    }
}
