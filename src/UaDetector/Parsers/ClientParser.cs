using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions;
using UaDetector.Abstractions.Models;
using UaDetector.Parsers.Clients;

namespace UaDetector.Parsers;

public sealed class ClientParser : IClientParser
{
    private const string CacheKeyPrefix = "client";
    private readonly IUaDetectorCache? _cache;
    private readonly UaDetectorOptions _uaDetectorOptions;
    private readonly BotParser _botParser;
    internal readonly IReadOnlyList<ClientParserBase> ClientParsers;

    public ClientParser(UaDetectorOptions? uaDetectorOptions = null)
    {
        _uaDetectorOptions = uaDetectorOptions ?? new UaDetectorOptions();
        _cache = uaDetectorOptions?.Cache;
        _botParser = new BotParser();

        ClientParsers =
        [
            new FeedReaderParser(_uaDetectorOptions.VersionTruncation),
            new MobileAppParser(_uaDetectorOptions.VersionTruncation),
            new MediaPlayerParser(_uaDetectorOptions.VersionTruncation),
            new PimParser(_uaDetectorOptions.VersionTruncation),
            new LibraryParser(_uaDetectorOptions.VersionTruncation),
        ];
    }

    public bool TryParse(string userAgent, [NotNullWhen(true)] out ClientInfo? result)
    {
        return TryParse(userAgent, ImmutableDictionary<string, string?>.Empty, out result);
    }

    public bool TryParse(
        string userAgent,
        IDictionary<string, string?> headers,
        [NotNullWhen(true)] out ClientInfo? result
    )
    {
        var clientHints = ParserExtensions.CreateClientHints(userAgent, headers);

        if (_cache is null)
        {
            return TryParseUncached(userAgent, clientHints, out result);
        }

        var cacheKey = ParserExtensions.BuildCacheKey(CacheKeyPrefix, userAgent, clientHints);

        if (_cache.TryGet(cacheKey, out result))
        {
            return result is not null;
        }

        var found = TryParseUncached(userAgent, clientHints, out result);
        _cache.Set(cacheKey, result);
        return found;
    }

    private bool TryParseUncached(
        string userAgent,
        ClientHints clientHints,
        [NotNullWhen(true)] out ClientInfo? result
    )
    {
        if (!_uaDetectorOptions.DisableBotDetection && _botParser.IsBot(userAgent))
        {
            result = null;
            return false;
        }

        return TryParse(userAgent, clientHints, out result);
    }

    internal bool TryParse(
        string userAgent,
        ClientHints clientHints,
        [NotNullWhen(true)] out ClientInfo? result
    )
    {
        foreach (var parser in ClientParsers)
        {
            if (parser.TryParse(userAgent, clientHints, out result))
            {
                return true;
            }
        }

        result = null;
        return false;
    }

    internal bool IsClient(string userAgent, ClientHints clientHints)
    {
        foreach (var parser in ClientParsers)
        {
            if (parser.IsClient(userAgent, clientHints))
            {
                return true;
            }
        }

        return false;
    }
}
