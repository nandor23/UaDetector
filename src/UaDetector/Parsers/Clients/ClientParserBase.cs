using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Clients;

internal abstract class ClientParserBase
{
    private readonly VersionTruncation _versionTruncation;

    protected ClientParserBase(VersionTruncation versionTruncation)
    {
        _versionTruncation = versionTruncation;
    }

    public abstract bool IsClient(string userAgent, ClientHints clientHints);

    public abstract bool TryParse(
        string userAgent,
        ClientHints clientHints,
        [NotNullWhen(true)] out ClientInfo? result
    );

    protected bool TryParse(
        string userAgent,
        IReadOnlyList<Client> clients,
        RegexChunks chunks,
        [NotNullWhen(true)] out ClientInfoInternal? result
    )
    {
        if (!chunks.TryMatch(clients, userAgent, out var client, out var match))
        {
            result = null;
            return false;
        }

        result = new ClientInfoInternal
        {
            Name = ParserExtensions.FormatWithMatch(client.Name, match),
            Version = ParserExtensions.BuildVersion(client.Version, match, _versionTruncation),
        };

        return true;
    }
}
