using Shouldly;
using UaDetector.Abstractions;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Parsers;
using UaDetector.Tests.Fixtures.Models;
using UaDetector.Tests.Helpers;

namespace UaDetector.Tests.Tests;

public class UaDetectorTests
{
    [Test]
    public void UaDetector_Instantiation_ShouldNotThrowException()
    {
        Should.NotThrow(() => new UaDetector());
    }

    [Test]
    public void UaDetector_ShouldImplement_IUaDetector()
    {
        var uaDetector = new UaDetector();
        uaDetector.ShouldBeAssignableTo<IUaDetector>();
    }

    [Test]
    public void TryParse_WhenUserAgentIsEmpty_ShouldReturnFalse()
    {
        var uaDetector = new UaDetector();

        uaDetector.TryParse(string.Empty, out var result).ShouldBeFalse();
        result.ShouldBeNull();
    }

    [Test]
    public void TryParse_WhenUserAgentIsInvalid_ShouldReturnFalse()
    {
        var uaDetector = new UaDetector();

        uaDetector.TryParse("12345", out var result).ShouldBeFalse();
        result.ShouldBeNull();
    }

    [Test]
    [MethodDataSource(nameof(FixtureFileNames))]
    public async Task TryParse_ShouldReturnExpectedUserAgentInfo(string fixturePath)
    {
        var fixtures = await FixtureLoader.LoadAsync<UserAgentFixture>(fixturePath);
        var uaDetector = new UaDetector(
            new UaDetectorOptions { VersionTruncation = VersionTruncation.None }
        );

        FixtureAssert.ForEach(fixturePath, fixtures, fixture =>
        {
            bool isParsed = fixture.Headers is null
                ? uaDetector.TryParse(fixture.UserAgent, out var result)
                : uaDetector.TryParse(fixture.UserAgent, fixture.Headers, out result);

            if (
                fixture.Os is null
                && fixture.Browser is null
                && fixture.Client is null
                && fixture.Device is null
                && fixture.Bot is null
            )
            {
                isParsed.ShouldBeFalse();
                result.ShouldBeNull();
            }
            else
            {
                isParsed.ShouldBeTrue();
                result.ShouldNotBeNull();
                result.Os.ShouldBeEquivalentTo(fixture.Os);
                result.Browser.ShouldBeEquivalentTo(fixture.Browser);
                result.Client.ShouldBeEquivalentTo(fixture.Client);
                result.Device.ShouldBeEquivalentTo(fixture.Device);
                result.Bot.ShouldBeEquivalentTo(fixture.Bot);
            }
        });
    }

    [Test]
    [MethodDataSource(nameof(FixtureFileNames))]
    public async Task TryParse_ShouldProduceConsistentResultsAcrossParsers(string fixturePath)
    {
        var fixtures = await FixtureLoader.LoadAsync<UserAgentFixture>(fixturePath);
        var uaDetectorOptions = new UaDetectorOptions
        {
            VersionTruncation = VersionTruncation.None,
        };
        var uaDetector = new UaDetector(uaDetectorOptions);
        var osParser = new OsParser(uaDetectorOptions);
        var browserParser = new BrowserParser(uaDetectorOptions);
        var clientParser = new ClientParser(uaDetectorOptions);

        FixtureAssert.ForEach(fixturePath, fixtures, fixture =>
        {
            UserAgentInfo? userAgentInfo;
            OsInfo? osInfo;
            BrowserInfo? browserInfo;
            ClientInfo? clientInfo;

            if (fixture.Headers is null)
            {
                uaDetector.TryParse(fixture.UserAgent, out userAgentInfo);
                osParser.TryParse(fixture.UserAgent, out osInfo);
                browserParser.TryParse(fixture.UserAgent, out browserInfo);
                clientParser.TryParse(fixture.UserAgent, out clientInfo);
            }
            else
            {
                uaDetector.TryParse(fixture.UserAgent, fixture.Headers, out userAgentInfo);
                osParser.TryParse(fixture.UserAgent, fixture.Headers, out osInfo);
                browserParser.TryParse(fixture.UserAgent, fixture.Headers, out browserInfo);
                clientParser.TryParse(fixture.UserAgent, fixture.Headers, out clientInfo);
            }

            userAgentInfo?.Os.ShouldBeEquivalentTo(osInfo);
            userAgentInfo?.Browser.ShouldBeEquivalentTo(browserInfo);
            userAgentInfo?.Client.ShouldBeEquivalentTo(clientInfo);
        });
    }

    [Test]
    public void TryParse_WhenBotDetectionIsDisabled_ShouldReturnTrue()
    {
        var uaDetector = new UaDetector(new UaDetectorOptions { DisableBotDetection = true });
        var userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1; 360Spider";

        uaDetector.TryParse(userAgent, out var result).ShouldBeTrue();
        result.ShouldNotBeNull();
        result.Bot.ShouldBeNull();
    }

    [Test]
    public void TryParse_WhenBotDetectionIsEnabled_ShouldReturnTrue()
    {
        var uaDetector = new UaDetector();
        var userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1; 360Spider";

        uaDetector.TryParse(userAgent, out var result).ShouldBeTrue();
        result.ShouldNotBeNull();
        result.Bot.ShouldNotBeNull();
        result.Os.ShouldBeNull();
        result.Browser.ShouldBeNull();
        result.Client.ShouldBeNull();
        result.Device.ShouldBeNull();
    }

    [Test]
    public void TryParse_WhenBotSendsMobileClientHints_ShouldNotDetectMobileDevice()
    {
        var uaDetector = new UaDetector();
        var userAgent =
            "Mozilla/5.0 (Linux; Android 6.0.1; Nexus 5X Build/MMB29P) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/138.0.7204.183 Mobile Safari/537.36 (compatible; GoogleOther)";
        var headers = new Dictionary<string, string?>
        {
            ["Sec-CH-UA"] =
                "\"Not)A;Brand\";v=\"99\", \"Google Chrome\";v=\"138\", \"Chromium\";v=\"138\"",
            ["Sec-CH-UA-Platform"] = "Android",
            ["Sec-CH-UA-Mobile"] = "?1",
        };

        uaDetector.TryParse(userAgent, headers, out var result).ShouldBeTrue();
        result.ShouldNotBeNull();
        result.Bot.ShouldNotBeNull();
        ClientHints.Create(headers).IsMobile.ShouldBeTrue();
        result.Device.ShouldBeNull();
    }

    [Test]
    public void TryParse_WhenBrowserUserAgentContainsLibrary_ShouldReturnBrowser()
    {
        const string userAgent =
            "Mozilla/5.0 (Linux; Android 12; itel A632W) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/105.0.0.0 Mobile Safari/537.36 Apache-HttpClient/4.5.3";
        var uaDetector = new UaDetector();

        uaDetector.TryParse(userAgent, out var result).ShouldBeTrue();

        (result.Browser?.Name).ShouldBe("Chrome Mobile");
        result.Client.ShouldBeNull();
    }

    [Test]
    public void TryParse_WhenAppleDeviceHasUnknownOs_ShouldNotReturnDevice()
    {
        var uaDetector = new UaDetector();

        uaDetector.TryParse("FeeddlerPro/2.4 CFNetwork", out var result).ShouldBeTrue();

        result.Client.ShouldNotBeNull();
        result.Os.ShouldBeNull();
        result.Device.ShouldBeNull();
    }

    [Test]
    public void TryParse_WhenTelevisionHasDesktopFragment_ShouldReturnTelevision()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/84.0.4147.38 Safari/537.36 HbbTV/1.6.1 (+DRM; SHARP; 50FJ2E; 12.5.0.4176-84.42.14; ; com.roku.G000X; )";
        var uaDetector = new UaDetector();

        uaDetector.TryParse(userAgent, out var result).ShouldBeTrue();

        (result.Device?.Type).ShouldBe(DeviceType.Television);
    }

    [Test]
    public void TryParse_WhenDeviceRuleHasNoBrand_ShouldUseBrandFromOs()
    {
        const string userAgent =
            "Mozilla/5.0 (iPad; CPU OS 15_4 like Mac OS X; 1; 2.49.0.0; ; _TV_G36_2020;) SmartTvA/3.0.0";
        var uaDetector = new UaDetector();

        uaDetector.TryParse(userAgent, out var result).ShouldBeTrue();

        (result.Device?.Brand?.Name).ShouldBe("Apple");
    }

    [Test]
    public void TryParse_WhenUserAgentIsTooLong_ShouldTruncateUserAgent()
    {
        var userAgent = new string('a', ParserExtensions.MaxHeaderLength + 1);
        var cache = new RecordingCache();
        var uaDetector = new UaDetector(new UaDetectorOptions { Cache = cache });

        uaDetector.TryParse(userAgent, out _);

        cache
            .SetKeys.ShouldHaveSingleItem()
            .ShouldBe($"ua:{userAgent[..ParserExtensions.MaxHeaderLength]}");
    }

    [Test]
    public void TryParse_WhenBrandIsBlank_ShouldIgnoreBrand()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
        var headers = new Dictionary<string, string?> { ["Sec-CH-UA"] = "\" \";v=\"1\"" };
        var uaDetector = new UaDetector();

        uaDetector.TryParse(userAgent, headers, out var result).ShouldBeTrue();

        (result.Browser?.Name).ShouldBe("Chrome");
    }

    [Test]
    public void TryParse_WhenCacheProvided_ShouldStoreResultInCache()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1";
        var cache = new RecordingCache();
        var uaDetector = new UaDetector(new UaDetectorOptions { Cache = cache });

        uaDetector.TryParse(userAgent, out _).ShouldBeTrue();

        cache.SetKeys.ShouldHaveSingleItem().ShouldStartWith("ua:");
    }

    [Test]
    public void TryParse_WhenCalledTwiceWithSameUserAgent_ShouldServeSecondCallFromCache()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1";
        var cache = new RecordingCache();
        var uaDetector = new UaDetector(new UaDetectorOptions { Cache = cache });

        uaDetector.TryParse(userAgent, out _).ShouldBeTrue();
        int setsAfterFirstParse = cache.SetCount;

        uaDetector.TryParse(userAgent, out _).ShouldBeTrue();

        cache.SetCount.ShouldBe(setsAfterFirstParse);
        cache.GetKeys.Count(key => key.StartsWith("ua:")).ShouldBe(2);
    }

    [Test]
    public void TryParse_WhenServedFromCache_ShouldReturnSameResult()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1";
        var cache = new RecordingCache();
        var uaDetector = new UaDetector(new UaDetectorOptions { Cache = cache });

        uaDetector.TryParse(userAgent, out var first).ShouldBeTrue();
        uaDetector.TryParse(userAgent, out var second).ShouldBeTrue();

        second.ShouldBeEquivalentTo(first);
    }

    [Test]
    public void TryParse_WhenClientHintsDiffer_ShouldNotShareCachedResult()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
        var windows10Headers = new Dictionary<string, string?>
        {
            { "Sec-CH-UA-Platform", "\"Windows\"" },
            { "Sec-CH-UA-Platform-Version", "\"10.0.0\"" },
        };
        var windows11Headers = new Dictionary<string, string?>
        {
            { "Sec-CH-UA-Platform", "\"Windows\"" },
            { "Sec-CH-UA-Platform-Version", "\"15.0.0\"" },
        };
        var parser = new UaDetector(new UaDetectorOptions { Cache = new RecordingCache() });

        parser.TryParse(userAgent, windows10Headers, out var windows10).ShouldBeTrue();
        parser.TryParse(userAgent, windows11Headers, out var windows11).ShouldBeTrue();

        windows10.Os?.Version.ShouldBe("10");
        windows11.Os?.Version.ShouldBe("11");
    }

    [Test]
    public void TryParse_WhenClientHintsAreEqual_ShouldServeSecondCallFromCache()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
        var cache = new RecordingCache();
        var uaDetector = new UaDetector(new UaDetectorOptions { Cache = cache });

        uaDetector.TryParse(userAgent, CreateHeaders(), out _).ShouldBeTrue();
        int setsAfterFirstParse = cache.SetCount;

        uaDetector.TryParse(userAgent, CreateHeaders(), out _).ShouldBeTrue();

        cache.SetCount.ShouldBe(setsAfterFirstParse);

        static Dictionary<string, string?> CreateHeaders() =>
            new()
            {
                { "Sec-CH-UA-Platform", "\"Windows\"" },
                { "Sec-CH-UA-Platform-Version", "\"15.0.0\"" },
            };
    }

    [Test]
    public void TryParse_WhenNoCacheProvided_ShouldNotTouchCache()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1";
        var cache = new RecordingCache();
        var uaDetector = new UaDetector();

        uaDetector.TryParse(userAgent, out _).ShouldBeTrue();

        cache.GetCount.ShouldBe(0);
        cache.SetCount.ShouldBe(0);
    }

    public static IEnumerable<Func<string>> FixtureFileNames()
    {
        var fixturesPath = Path.Combine("Fixtures", "Resources", "Collections");

        foreach (var file in Directory.GetFiles(fixturesPath, "*.json"))
        {
            yield return () => file;
        }
    }
}
