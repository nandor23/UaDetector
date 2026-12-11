using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Clients;

internal sealed partial class FeedReaderParser : ClientParserBase
{
    [RegexSource("Resources/Clients/feed_readers.json")]
    internal static partial IReadOnlyList<Client> FeedReaders { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    public FeedReaderParser(VersionTruncation versionTruncation)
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

        if (TryParse(userAgent, FeedReaders, Chunks, out var clientInfo))
        {
            result = new ClientInfo
            {
                Type = ClientType.FeedReader,
                Name = clientInfo.Name,
                Version = clientInfo.Version,
            };
        }

        return result is not null;
    }
}
