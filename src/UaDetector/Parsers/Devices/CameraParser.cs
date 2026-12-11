using System.Diagnostics.CodeAnalysis;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Devices;

internal sealed partial class CameraParser : DeviceParserBase
{
    [RegexSource("Resources/Devices/cameras.json")]
    private static partial IReadOnlyList<Device> Cameras { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    public override bool TryParse(
        string userAgent,
        string restoredUserAgent,
        [NotNullWhen(true)] out DeviceInfoInternal? result
    )
    {
        if (Chunks.IsMatch(userAgent))
        {
            TryParse(restoredUserAgent, Cameras, Chunks, out result);
        }
        else
        {
            result = null;
        }

        return result is not null;
    }
}
