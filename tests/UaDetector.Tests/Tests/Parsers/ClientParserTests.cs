using Shouldly;
using UaDetector.Abstractions;
using UaDetector.Parsers;
using UaDetector.Parsers.Clients;
using UaDetector.Tests.Helpers;

namespace UaDetector.Tests.Tests.Parsers;

public class ClientParserTests
{
    [Test]
    public void ClientParser_Instantiation_ShouldNotThrowException()
    {
        Should.NotThrow(() => new ClientParser());
    }

    [Test]
    public void ClientParser_ShouldImplement_IClientParser()
    {
        var parser = new ClientParser();
        parser.ShouldBeAssignableTo<IClientParser>();
    }

    [Test]
    public void AppParsers_ShouldIncludeAllAppParsers()
    {
        var parser = new ClientParser();

        parser.AppParsers.Count.ShouldBe(4);
        parser.AppParsers.OfType<MobileAppParser>().Any().ShouldBeTrue();
        parser.AppParsers.OfType<MediaPlayerParser>().Any().ShouldBeTrue();
        parser.AppParsers.OfType<FeedReaderParser>().Any().ShouldBeTrue();
        parser.AppParsers.OfType<PimParser>().Any().ShouldBeTrue();
    }

    [Test]
    public void TryParse_WhenUserAgentIsTooLong_ShouldTruncateUserAgent()
    {
        var userAgent = new string('a', ParserExtensions.MaxHeaderLength + 1);
        var cache = new RecordingCache();
        var parser = new ClientParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _);

        cache
            .SetKeys.ShouldHaveSingleItem()
            .ShouldBe($"client:{userAgent[..ParserExtensions.MaxHeaderLength]}");
    }

    [Test]
    public void TryParse_WhenCacheProvided_ShouldStoreResultInCache()
    {
        const string userAgent = "okhttp/3.12.1";
        var cache = new RecordingCache();
        var parser = new ClientParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _);

        cache.SetKeys.ShouldHaveSingleItem().ShouldStartWith("client:");
    }

    [Test]
    public void TryParse_WhenCalledTwiceWithSameUserAgent_ShouldServeSecondCallFromCache()
    {
        const string userAgent = "okhttp/3.12.1";
        var cache = new RecordingCache();
        var parser = new ClientParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _);
        int setsAfterFirstParse = cache.SetCount;

        parser.TryParse(userAgent, out _);

        cache.SetCount.ShouldBe(setsAfterFirstParse);
        cache.GetKeys.Count(key => key.StartsWith("client:")).ShouldBe(2);
    }

    [Test]
    public void TryParse_WhenUserAgentIsBot_ShouldServeSecondCallFromCache()
    {
        const string userAgent =
            "Mozilla/5.0 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)";
        var cache = new RecordingCache();
        var parser = new ClientParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _).ShouldBeFalse();
        parser.TryParse(userAgent, out _).ShouldBeFalse();

        cache.GetCount.ShouldBe(2);
        cache.SetCount.ShouldBe(1);
    }

    [Test]
    public void TryParse_WhenClientHintsDiffer_ShouldNotShareCachedResult()
    {
        const string userAgent =
            "Mozilla/5.0 (Linux; Android 13; SM-S918B) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/120.0.0.0 Mobile Safari/537.36";
        var anyDeskHeaders = new Dictionary<string, string?>
        {
            { "X-Requested-With", "com.anydesk.anydeskandroid" },
        };
        var aolHeaders = new Dictionary<string, string?>
        {
            { "X-Requested-With", "com.aol.mobile.aolapp" },
        };
        var parser = new ClientParser(new UaDetectorOptions { Cache = new RecordingCache() });

        parser.TryParse(userAgent, anyDeskHeaders, out var anyDesk).ShouldBeTrue();
        parser.TryParse(userAgent, aolHeaders, out var aol).ShouldBeTrue();

        anyDesk.Name.ShouldBe("AnyDesk Remote Desktop");
        aol.Name.ShouldBe("AOL");
    }
}
