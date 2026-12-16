using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions;
using UaDetector.Abstractions.Models;
using UaDetector.Parsers.Clients;
using UaDetector.Utilities;

namespace UaDetector.Parsers;

public sealed class ClientParser : IClientParser
{
    private const string CacheKeyPrefix = "client";
    private readonly IUaDetectorCache? _cache;
    private readonly UaDetectorOptions _uaDetectorOptions;
    private readonly BotParser _botParser;
    private readonly LibraryParser _libraryParser;
    internal readonly IReadOnlyList<ClientParserBase> AppParsers;

    public ClientParser(UaDetectorOptions? uaDetectorOptions = null)
    {
        _uaDetectorOptions = uaDetectorOptions ?? new UaDetectorOptions();
        _cache = uaDetectorOptions?.Cache;
        _botParser = new BotParser();

        AppParsers =
        [
            new FeedReaderParser(_uaDetectorOptions.VersionTruncation),
            new MobileAppParser(_uaDetectorOptions.VersionTruncation),
            new MediaPlayerParser(_uaDetectorOptions.VersionTruncation),
            new PimParser(_uaDetectorOptions.VersionTruncation),
        ];

        _libraryParser = new LibraryParser(_uaDetectorOptions.VersionTruncation);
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
        userAgent = userAgent.Truncate(ParserExtensions.MaxHeaderLength);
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

        return TryParseApp(userAgent, clientHints, out result)
            || TryParseLibrary(userAgent, clientHints, out result);
    }

    internal bool TryParseApp(
        string userAgent,
        ClientHints clientHints,
        [NotNullWhen(true)] out ClientInfo? result
    )
    {
        foreach (var parser in AppParsers)
        {
            if (parser.TryParse(userAgent, clientHints, out result))
            {
                return true;
            }
        }

        result = null;
        return false;
    }

    internal bool TryParseLibrary(
        string userAgent,
        ClientHints clientHints,
        [NotNullWhen(true)] out ClientInfo? result
    )
    {
        return _libraryParser.TryParse(userAgent, clientHints, out result);
    }

    internal bool IsApp(string userAgent, ClientHints clientHints)
    {
        foreach (var parser in AppParsers)
        {
            if (parser.IsClient(userAgent, clientHints))
            {
                return true;
            }
        }

        return false;
    }
}
