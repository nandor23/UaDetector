using UaDetector.Parsers;
using UaDetector.Parsers.Browsers;
using UaDetector.Parsers.Clients;
using UaDetector.Registries;

namespace UaDetector.DocsGenerator;

internal static class SupportedLists
{
    // Names behind templates such as "Microsoft Office $1", "Podkicker$1" and "radio.$1".
    private static readonly string[] TemplatedMobileApps =
    [
        "Microsoft Office Access",
        "Microsoft Office Excel",
        "Microsoft Office OneDrive for Business",
        "Microsoft Office OneNote",
        "Microsoft Office PowerPoint",
        "Microsoft Office Project",
        "Microsoft Office Publisher",
        "Microsoft Office Visio",
        "Microsoft Office Word",
        "Podkicker",
        "Podkicker Pro",
        "Podkicker Classic",
        "radio.at",
        "radio.de",
        "radio.dk",
        "radio.es",
        "radio.fr",
        "radio.it",
        "radio.pl",
        "radio.pt",
        "radio.se",
        "radio.net",
    ];

    /// <summary>
    /// Supported names by README marker.
    /// </summary>
    public static readonly Dictionary<string, IEnumerable<string>> All = new()
    {
        ["OPERATING-SYSTEMS"] = OsRegistry.OsCodeMappings.Values,
        ["BROWSERS"] = BrowserRegistry.BrowserNameMappings.Keys.Concat(
            BrowserHintParser.Hints.Values
        ),
        ["BROWSER-ENGINES"] = EngineParser.EngineNames,
        ["MOBILE-APPS"] = MobileAppParser
            .MobileApps.Select(app => app.Name)
            .Concat(AppHintParser.Hints.Values)
            .Concat(TemplatedMobileApps),
        ["MEDIA-PLAYERS"] = MediaPlayerParser.MediaPlayers.Select(player => player.Name),
        ["LIBRARIES"] = LibraryParser.Libraries.Select(library => library.Name),
        ["FEED-READERS"] = FeedReaderParser.FeedReaders.Select(reader => reader.Name),
        ["PERSONAL-INFORMATION-MANAGERS"] = PimParser.PersonalInformationManagers.Select(pim =>
            pim.Name
        ),
        ["DEVICE-BRANDS"] = BrandRegistry
            .BrandNameMappings.Keys.Concat(BrandRegistry.LegacyBrandNameMappings.Keys)
            .Concat(VendorFragmentParser.VendorFragments.Select(fragment => fragment.Brand)),
        ["BOTS"] = BotParser.Bots.Select(bot => bot.Name).Where(name => name != "Generic Bot"),
    };
}
