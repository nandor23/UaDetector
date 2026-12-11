using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using UaDetector.Abstractions.Constants;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Browsers;

internal static partial class EngineParser
{
    [RegexSource("Resources/Browsers/browser_engines.json")]
    private static partial IReadOnlyList<Engine> Engines { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    internal static readonly FrozenSet<string> EngineNames = new[]
    {
        BrowserEngines.WebKit,
        BrowserEngines.Blink,
        BrowserEngines.Trident,
        BrowserEngines.TextBased,
        BrowserEngines.Dillo,
        BrowserEngines.Icab,
        BrowserEngines.Elektra,
        BrowserEngines.Presto,
        BrowserEngines.Clecko,
        BrowserEngines.Gecko,
        BrowserEngines.Khtml,
        BrowserEngines.NetFront,
        BrowserEngines.Edge,
        BrowserEngines.NetSurf,
        BrowserEngines.Servo,
        BrowserEngines.Goanna,
        BrowserEngines.EkiohFlow,
        BrowserEngines.Arachne,
        BrowserEngines.LibWeb,
        BrowserEngines.Maple,
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public static bool TryParse(string userAgent, [NotNullWhen(true)] out string? result)
    {
        if (!Chunks.TryMatch(Engines, userAgent, out var engine, out var match))
        {
            result = null;
            return false;
        }

        var name = ParserExtensions.FormatWithMatch(engine.Name, match);

        return EngineNames.TryGetValue(name, out result);
    }
}
