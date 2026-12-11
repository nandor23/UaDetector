using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Clients;

internal sealed partial class MobileAppParser : ClientParserBase
{
    [RegexSource("Resources/Clients/mobile_apps.json")]
    internal static partial IReadOnlyList<Client> MobileApps { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    public MobileAppParser(VersionTruncation versionTruncation)
        : base(versionTruncation) { }

    public override bool IsClient(string userAgent, ClientHints clientHints)
    {
        return Chunks.IsMatch(userAgent) || AppHintParser.IsMobileApp(clientHints);
    }

    public override bool TryParse(
        string userAgent,
        ClientHints clientHints,
        [NotNullWhen(true)] out ClientInfo? result
    )
    {
        result = null;

        TryParse(userAgent, MobileApps, Chunks, out var clientInfo);

        var name = clientInfo?.Name;
        var version = clientInfo?.Version;

        if (AppHintParser.TryParseAppName(clientHints, out var appName) && appName != name)
        {
            name = appName;
            version = null;
        }

        result = name is null or { Length: 0 }
            ? null
            : new ClientInfo
            {
                Type = ClientType.MobileApp,
                Name = name,
                Version = version,
            };

        return result is not null;
    }
}
