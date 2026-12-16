using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions;
using UaDetector.Abstractions.Models;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers;

public sealed partial class BotParser : IBotParser
{
    [RegexSource("Resources/bots.json")]
    internal static partial IReadOnlyList<Bot> Bots { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    private const string ParseCacheKeyPrefix = "bot";
    private const string IsBotCacheKeyPrefix = "isbot";
    private readonly IUaDetectorCache? _cache;

    public BotParser(BotParserOptions? botOptions = null)
    {
        _cache = botOptions?.Cache;
    }

    public bool TryParse(string userAgent, [NotNullWhen(true)] out BotInfo? result)
    {
        userAgent = userAgent.Truncate(ParserExtensions.MaxHeaderLength);

        if (_cache is null)
        {
            return TryParseUncached(userAgent, out result);
        }

        var cacheKey = $"{ParseCacheKeyPrefix}:{userAgent}";

        if (_cache.TryGet(cacheKey, out result))
        {
            return result is not null;
        }

        var found = TryParseUncached(userAgent, out result);
        _cache.Set(cacheKey, result);
        return found;
    }

    private static bool TryParseUncached(string userAgent, [NotNullWhen(true)] out BotInfo? result)
    {
        if (!Chunks.TryMatch(Bots, userAgent, out var bot, out var match))
        {
            result = null;
            return false;
        }

        result = new BotInfo
        {
            Name = !string.IsNullOrEmpty(bot.Name)
                ? ParserExtensions.FormatWithMatch(bot.Name, match)
                : bot.Name,
            Category = bot.Category,
            Url = bot.Url,
            Producer = bot.Producer is null
                ? null
                : new ProducerInfo { Name = bot.Producer?.Name, Url = bot.Producer?.Url },
        };

        return true;
    }

    public bool IsBot(string userAgent)
    {
        userAgent = userAgent.Truncate(ParserExtensions.MaxHeaderLength);

        if (_cache is null)
        {
            return Chunks.IsMatch(userAgent);
        }

        var cacheKey = $"{IsBotCacheKeyPrefix}:{userAgent}";

        if (_cache.TryGet(cacheKey, out bool result))
        {
            return result;
        }

        result = Chunks.IsMatch(userAgent);
        _cache.Set(cacheKey, result);
        return result;
    }
}
