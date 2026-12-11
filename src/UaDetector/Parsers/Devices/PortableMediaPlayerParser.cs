using System.Diagnostics.CodeAnalysis;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Devices;

internal sealed partial class PortableMediaPlayerParser : DeviceParserBase
{
    [RegexSource("Resources/Devices/portable_media_players.json")]
    private static partial IReadOnlyList<Device> PortableMediaPlayers { get; }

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
            TryParse(restoredUserAgent, PortableMediaPlayers, Chunks, out result);
        }
        else
        {
            result = null;
        }

        return result is not null;
    }
}
