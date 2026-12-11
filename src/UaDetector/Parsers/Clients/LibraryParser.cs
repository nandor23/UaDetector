using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Clients;

internal sealed partial class LibraryParser : ClientParserBase
{
    [RegexSource("Resources/Clients/libraries.json")]
    internal static partial IReadOnlyList<Client> Libraries { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    public LibraryParser(VersionTruncation versionTruncation)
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

        if (TryParse(userAgent, Libraries, Chunks, out var clientInfo))
        {
            result = new ClientInfo
            {
                Type = ClientType.Library,
                Name = clientInfo.Name,
                Version = clientInfo.Version,
            };
        }

        return result is not null;
    }
}
