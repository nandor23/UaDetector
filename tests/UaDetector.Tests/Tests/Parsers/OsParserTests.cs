using Shouldly;
using UaDetector.Abstractions;
using UaDetector.Abstractions.Enums;
using UaDetector.Abstractions.Models;
using UaDetector.Parsers;
using UaDetector.Registries;
using UaDetector.Tests.Fixtures.Models;
using UaDetector.Tests.Helpers;

namespace UaDetector.Tests.Tests.Parsers;

public class OsParserTests
{
    [Test]
    public void OsParser_Instantiation_ShouldNotThrowException()
    {
        Should.NotThrow(() => new OsParser());
    }

    [Test]
    public void OsParser_ShouldImplement_IOsParser()
    {
        var parser = new OsParser();
        parser.ShouldBeAssignableTo<IOsParser>();
    }

    [Test]
    public void OperatingSystems_ShouldContainKeyForAllOsNames()
    {
        var osNames = OsParser.OperatingSystems.Where(os => os.Name != "$1").Select(os => os.Name);

        foreach (var osName in osNames)
        {
            OsRegistry.TryGetOsCode(osName, out var osCode).ShouldBeTrue();
            osCode.ShouldNotBeNull();
        }
    }

    [Test]
    public void OsFamilyMapping_ShouldContainKeyForAllOsCodes()
    {
        foreach (OsCode osCode in Enum.GetValues<OsCode>())
        {
            bool contains = false;

            foreach (var osFamily in OsParser.OsFamilyMappings)
            {
                if (osFamily.Value.Contains(osCode))
                {
                    contains = true;
                    break;
                }
            }

            contains.ShouldBeTrue();
        }
    }

    [Test]
    public async Task TryParse_WithFixtureData_ShouldReturnExpectedOsInfo()
    {
        var fixturePath = Path.Combine("Fixtures", "Resources", "operating_systems.json");
        var fixtures = await FixtureLoader.LoadAsync<OsFixture>(fixturePath);
        var parser = new OsParser(
            new UaDetectorOptions { VersionTruncation = VersionTruncation.None }
        );

        FixtureAssert.ForEach(fixturePath, fixtures, fixture =>
        {
            OsInfo? result;

            if (fixture.Headers is null)
            {
                parser.TryParse(fixture.UserAgent, out result).ShouldBeTrue();
            }
            else
            {
                parser.TryParse(fixture.UserAgent, fixture.Headers, out result).ShouldBeTrue();
            }

            result.ShouldNotBeNull();
            result.Name.ShouldBe(fixture.Os.Name);
            result.Code.ShouldBe(fixture.Os.Code);
            result.Version.ShouldBe(fixture.Os.Version);
            result.CpuArchitecture.ShouldBe(fixture.Os.CpuArchitecture);
            result.Family.ShouldBe(fixture.Os.Family);
        });
    }

    [Test]
    public void TryParse_WhenPlatformVersionHasNoMajorVersion_ShouldUseVersionFromUserAgent()
    {
        const string userAgent =
            "Mozilla/5.0 (Linux; Android 11; Elite F55) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/87.0.4280.141 Mobile Safari/537.36";
        var headers = new Dictionary<string, string?>
        {
            { "Sec-CH-UA-Platform", "Android" },
            { "Sec-CH-UA-Platform-Version", "0.3.0" },
        };
        var parser = new OsParser();

        parser.TryParse(userAgent, headers, out var result).ShouldBeTrue();

        result.Version.ShouldBe("11");
    }

    [Test]
    public void TryParse_WhenUserAgentIsTooLong_ShouldTruncateUserAgent()
    {
        var userAgent = new string('a', ParserExtensions.MaxHeaderLength + 1);
        var cache = new RecordingCache();
        var parser = new OsParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _);

        cache
            .SetKeys.ShouldHaveSingleItem()
            .ShouldBe($"os:{userAgent[..ParserExtensions.MaxHeaderLength]}");
    }

    [Test]
    public void TryParse_WhenCacheProvided_ShouldStoreResultInCache()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1";
        var cache = new RecordingCache();
        var parser = new OsParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _).ShouldBeTrue();

        cache.SetKeys.ShouldHaveSingleItem().ShouldStartWith("os:");
    }

    [Test]
    public void TryParse_WhenCalledTwiceWithSameUserAgent_ShouldServeSecondCallFromCache()
    {
        const string userAgent =
            "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.1 (KHTML, like Gecko) Chrome/21.0.1180.89 Safari/537.1";
        var cache = new RecordingCache();
        var parser = new OsParser(new UaDetectorOptions { Cache = cache });

        parser.TryParse(userAgent, out _).ShouldBeTrue();
        int setsAfterFirstParse = cache.SetCount;

        parser.TryParse(userAgent, out _).ShouldBeTrue();

        cache.SetCount.ShouldBe(setsAfterFirstParse);
        cache.GetKeys.Count(key => key.StartsWith("os:")).ShouldBe(2);
    }

    [Test]
    public void TryParse_WhenUserAgentIsBot_ShouldServeSecondCallFromCache()
    {
        const string userAgent =
            "Mozilla/5.0 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)";
        var cache = new RecordingCache();
        var parser = new OsParser(new UaDetectorOptions { Cache = cache });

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
        var parser = new OsParser(new UaDetectorOptions { Cache = new RecordingCache() });

        parser.TryParse(userAgent, windows10Headers, out var windows10).ShouldBeTrue();
        parser.TryParse(userAgent, windows11Headers, out var windows11).ShouldBeTrue();

        windows10.Version.ShouldBe("10");
        windows11.Version.ShouldBe("11");
    }
}
