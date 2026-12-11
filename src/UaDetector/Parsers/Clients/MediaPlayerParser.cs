using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Clients;

internal sealed partial class MediaPlayerParser : ClientParserBase
{
    [RegexSource("Resources/Clients/media_players.json")]
    internal static partial IReadOnlyList<Client> MediaPlayers { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    public MediaPlayerParser(VersionTruncation versionTruncation)
        : base(versionTruncation) { }

    public override bool IsClient(string userAgent, ClientHints _)
    {
        return Chunks.IsMatch(userAgent);
    }

    public override bool TryParse(
        string userAgent,
        ClientHints _,
        [NotNullWhen(true)] out ClientInfo? result
    )
    {
        result = null;

        if (TryParse(userAgent, MediaPlayers, Chunks, out var clientInfo))
        {
            result = new ClientInfo
            {
                Type = ClientType.MediaPlayer,
                Name = clientInfo.Name,
                Version = clientInfo.Version,
            };
        }

        return result is not null;
    }
}
