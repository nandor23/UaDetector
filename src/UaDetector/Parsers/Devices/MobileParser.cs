using System.Diagnostics.CodeAnalysis;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Devices;

internal sealed partial class MobileParser : DeviceParserBase
{
    [RegexSource("Resources/Devices/mobiles.json")]
    private static partial IReadOnlyList<Device> Mobiles { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    public override bool TryParse(
        string userAgent,
        string restoredUserAgent,
        [NotNullWhen(true)] out DeviceInfoInternal? result
    )
    {
        return TryParse(restoredUserAgent, Mobiles, Chunks, out result);
    }
}
