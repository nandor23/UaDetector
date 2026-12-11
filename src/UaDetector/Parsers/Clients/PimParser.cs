using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Clients;

internal sealed partial class PimParser : ClientParserBase
{
    [RegexSource("Resources/Clients/pims.json")]
    internal static partial IReadOnlyList<Client> PersonalInformationManagers { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    public PimParser(VersionTruncation versionTruncation)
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

        if (TryParse(userAgent, PersonalInformationManagers, Chunks, out var clientInfo))
        {
            result = new ClientInfo
            {
                Type = ClientType.PersonalInformationManager,
                Name = clientInfo.Name,
                Version = clientInfo.Version,
            };
        }

        return result is not null;
    }
}
