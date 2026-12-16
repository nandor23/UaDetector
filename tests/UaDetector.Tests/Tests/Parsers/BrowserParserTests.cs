using Shouldly;
using UaDetector.Abstractions;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Parsers;
using UaDetector.Registries;
using UaDetector.Tests.Fixtures.Models;
using UaDetector.Tests.Helpers;
using UaDetector.Utilities;

namespace UaDetector.Tests.Tests.Parsers;

public class BrowserParserTests
{
    [Test]
    public void BrowserParser_Instantiation_ShouldNotThrowException()
    {
        Should.NotThrow(() => new BrowserParser());
    }

    [Test]
    public void BrowserParser_ShouldImplement_IBrowserParser()
    {
        var parser = new BrowserParser();
        parser.ShouldBeAssignableTo<IBrowserParser>();
    }

    [Test]
    public void Browsers_ShouldContainKeysForAllBrowserNames()
    {
        var browserNames = BrowserParser.Browsers.Select(rule => rule.Name);

        foreach (var browserName in browserNames)
        {
            BrowserRegistry.BrowserNameMappings.ShouldContainKey(browserName);
        }
    }

    [Test]
    public void CompactToFullNameMapping_ShouldContainKeyForAllUniqueNames()
    {
        var duplicateCompactNames = BrowserRegistry
            .BrowserCodeMappings.Values.Select(x => x.RemoveSpaces())
            .GroupBy(x => x)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

        var browserNames = new List<string>();

        foreach (var name in BrowserRegistry.BrowserNameMappings.Keys)
        {
            var compactName = name.RemoveSpaces();

            if (!duplicateCompactNames.Contains(compactName))
            {
                browserNames.Add(compactName);
            }
        }

        foreach (var name in browserNames)
        {
            BrowserParser.CompactToFullNameMappings.ShouldContainKey(name);
        }
    }

    [Test]
    public async Task TryParse_WithFixtureData_ShouldReturnExpectedBrowserInfo()
    {
        var fixturePath = Path.Combine("Fixtures", "Resources", "browsers.json");
        var fixtures = await FixtureLoader.LoadAsync<BrowserFixture>(fixturePath);
        var parser = new BrowserParser(
            new UaDetectorOptions { VersionTruncation = VersionTruncation.None }
        );

        FixtureAssert.ForEach(fixturePath, fixtures, fixture =>
        {
            BrowserInfo? result;

            if (fixture.Headers is null)
            {
                parser.TryParse(fixture.UserAgent, out result).ShouldBeTrue();
            }
            else
            {
                parser.TryParse(fixture.UserAgent, fixture.Headers, out result).ShouldBeTrue();
            }

            result.ShouldNotBeNull();
            result.Name.ShouldBe(fixture.Browser.Name);
            result.Code.ShouldBe(fixture.Browser.Code);
            result.Version.ShouldBe(fixture.Browser.Version);
            result.Family.ShouldBe(fixture.Browser.Family);
        });
    }

    [Test]
    public void TryParse_WhenUserAgentContainsLibrary_ShouldReturnBrowser()
    {
        const string userAgent =
            "Mozilla/5.0 (Linux; Android 12; itel A632W) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/105.0.0.0 Mobile Safari/537.36 Apache-HttpClient/4.5.3";
        var parser = new BrowserParser();

        parser.TryParse(userAgent, out var result).ShouldBeTrue();

        result.Name.ShouldBe("Chrome Mobile");
    }

    [Test]
    public void TryParse_WhenDuckDuckGoIsOnlyInClientHints_ShouldNotReturnVersion()
    {
        var headers = new Dictionary<string, string?>
        {
            { "Sec-CH-UA", "\"DuckDuckGo\";v=\"123\", \"Chromium\";v=\"123\"" },
        };
        var parser = new BrowserParser();

        parser
            .TryParse("LOEWE/TV HBBTV/1.0 CE-HTML/1.0 SL150/14.16.0", headers, out var result)
            .ShouldBeTrue();

        result.Name.ShouldBe("DuckDuckGo Privacy Browser");
        result.Version.ShouldBeNull();
    }

    [Test]
    public void TryParse_WhenUserAgentIsTooLong_ShouldTruncateUserAgent()
    {
        var userAgent = new string('a', ParserExtensions.MaxHeaderLength + 1);
        var cache = new RecordingCache();
        var parser = new BrowserParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _);

        cache
            .SetKeys.ShouldHaveSingleItem()
            .ShouldBe($"browser:{userAgent[..ParserExtensions.MaxHeaderLength]}");
    }

    [Test]
    public void TryParse_WhenCacheProvided_ShouldStoreResultInCache()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1";
        var cache = new RecordingCache();
        var parser = new BrowserParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _).ShouldBeTrue();

        cache.SetKeys.ShouldHaveSingleItem().ShouldStartWith("browser:");
    }

    [Test]
    public void TryParse_WhenCalledTwiceWithSameUserAgent_ShouldServeSecondCallFromCache()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1";
        var cache = new RecordingCache();
        var parser = new BrowserParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _).ShouldBeTrue();
        int setsAfterFirstParse = cache.SetCount;

        parser.TryParse(userAgent, out _).ShouldBeTrue();

        cache.SetCount.ShouldBe(setsAfterFirstParse);
        cache.GetKeys.Count(key => key.StartsWith("browser:")).ShouldBe(2);
    }

    [Test]
    public void TryParse_WhenUserAgentIsBot_ShouldServeSecondCallFromCache()
    {
        const string userAgent =
            "Mozilla/5.0 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)";
        var cache = new RecordingCache();
        var parser = new BrowserParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _).ShouldBeFalse();
        parser.TryParse(userAgent, out _).ShouldBeFalse();

        cache.GetCount.ShouldBe(2);
        cache.SetCount.ShouldBe(1);
    }

    [Test]
    public void TryParse_WhenClientHintsDiffer_ShouldNotShareCachedResult()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
        var chromeHeaders = new Dictionary<string, string?>
        {
            { "Sec-CH-UA-Full-Version-List", "\"Google Chrome\";v=\"120.0.6099.130\"" },
        };
        var braveHeaders = new Dictionary<string, string?>
        {
            { "Sec-CH-UA-Full-Version-List", "\"Brave\";v=\"120.0.6099.130\"" },
        };
        var parser = new BrowserParser(new UaDetectorOptions { Cache = new RecordingCache() });

        parser.TryParse(userAgent, chromeHeaders, out var chrome).ShouldBeTrue();
        parser.TryParse(userAgent, braveHeaders, out var brave).ShouldBeTrue();

        chrome.Name.ShouldBe("Chrome");
        brave.Name.ShouldBe("Brave");
    }
}
