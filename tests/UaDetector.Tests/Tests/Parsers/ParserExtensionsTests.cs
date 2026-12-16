using Shouldly;
using UaDetector.Parsers;

namespace UaDetector.Tests.Tests.Parsers;

public class ParserExtensionsTests
{
    [Test]
    [MethodDataSource(nameof(UserAgentTestData))]
    public void HasUserAgentClientHintsFragment_ReturnsExpectedResult(
        string userAgent,
        bool expectedResult
    )
    {
        var result = ParserExtensions.HasUserAgentClientHintsFragment(userAgent);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [MethodDataSource(nameof(CreateClientHintsTestData))]
    public void CreateClientHints_ReturnsExpectedApp(
        string userAgent,
        string appHeader,
        string expectedApp
    )
    {
        var headers = new Dictionary<string, string?> { ["x-requested-with"] = appHeader };

        var clientHints = ParserExtensions.CreateClientHints(userAgent, headers);

        clientHints.App.ShouldBe(expectedApp);
    }

    [Test]
    [Arguments("Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36")]
    [Arguments("Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36")]
    public void TryRestoreUserAgent_WhenModelIsLong_ShouldTruncateResult(string userAgent)
    {
        var headers = new Dictionary<string, string?>
        {
            ["Sec-CH-UA-Model"] = new string('a', ParserExtensions.MaxHeaderLength),
        };

        ParserExtensions
            .TryRestoreUserAgent(userAgent, ClientHints.Create(headers), out var result)
            .ShouldBeTrue();

        result.Length.ShouldBe(ParserExtensions.MaxHeaderLength);
    }

    [Test]
    public void TryRestoreUserAgent_WhenModelContainsDollarSign_ShouldInsertModelUnchanged()
    {
        const string userAgent = "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36";
        var headers = new Dictionary<string, string?> { ["Sec-CH-UA-Model"] = "$0" };

        ParserExtensions
            .TryRestoreUserAgent(userAgent, ClientHints.Create(headers), out var result)
            .ShouldBeTrue();

        result.ShouldBe("Mozilla/5.0 (Linux; Android 10; $0) AppleWebKit/537.36");
    }

    public static IEnumerable<(
        string userAgent,
        string appHeader,
        string expectedApp
    )> CreateClientHintsTestData()
    {
        yield return (
            "Mozilla/5.0 [FBAB/com.dopuz.klotski.riddle]",
            "com.example.header",
            "com.example.header"
        );
        yield return (
            "Mozilla/5.0 [FBAB/com.dopuz.klotski.riddle]",
            "XMLHttpRequest",
            "com.dopuz.klotski.riddle"
        );
    }

    public static IEnumerable<(string useragent, bool result)> UserAgentTestData()
    {
        yield return (
            "Mozilla/5.0 (Linux; Android 9; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/138.0.7204.180 Mobile Safari/537.36 Telegram-Android/12.2.10 (Zte ZTE Blade A3 2020RU; Android 9; SDK 28; LOW)",
            false
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/142.0.7444.171 Mobile Safari/537.36 Telegram-Android/12.2.7 (Itel itel W5006X; Android 10; SDK 29; LOW)",
            false
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 16; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/142.0.7444.171 Mobile Safari/537.36",
            true
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 14; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/139.0.0.0 Mobile Safari/537.36",
            true
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 11) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/126.0.0.0 Mobile DuckDuckGo/5 Safari/537.36",
            true
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 15; K) Telegram-Android/12.2.10 (Tecno TECNO CL6; Android 15; SDK 35; AVERAGE)",
            false
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/142.0.0.0 Mobile Safari/537.36",
            true
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/123.0.0.0 Mobile Safari/537.36 AlohaBrowser/5.10.4",
            true
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/132.0.227.6834 Safari/537.36  SberBrowser/3.4.0.1123",
            true
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 14; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/139.0.7232.2 Mobile Safari/537.36 YaApp_Android/22.116.1 YaSearchBrowser/9.20",
            true
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like G -ecko) Chrome/142.0.0.0 Safari/537.36 EdgA/142.0.0.0",
            true
        );
        yield return (
            "Mozilla/5.0 (Linux; Android 10; K) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/123.0.6312.118 Mobile Safari/537.36 XiaoMi/MiuiBrowser/14.33.0-gn",
            true
        );
    }

    [Test]
    [Arguments("Sec-CH-UA-Arch", "\"x86\"", "\"arm\"")]
    [Arguments("Sec-CH-UA-Bitness", "\"32\"", "\"64\"")]
    [Arguments("Sec-CH-UA-Model", "\"SM-S918B\"", "\"Pixel 8\"")]
    [Arguments("Sec-CH-UA-Platform", "\"Windows\"", "\"macOS\"")]
    [Arguments("Sec-CH-UA-Platform-Version", "\"10.0.0\"", "\"15.0.0\"")]
    [Arguments("Sec-CH-UA-Full-Version", "\"119.0\"", "\"120.0\"")]
    [Arguments("Sec-CH-UA", "\"Brave\";v=\"120\"", "\"Chromium\";v=\"120\"")]
    [Arguments("Sec-CH-UA", "\"Brave\";v=\"119\"", "\"Brave\";v=\"120\"")]
    [Arguments("X-Requested-With", "com.aol.mobile.aolapp", "com.ayoba.ayoba")]
    [Arguments("Sec-CH-UA-Form-Factors", "\"Tablet\"", "\"Desktop\"")]
    public void BuildCacheKey_WhenClientHintDiffers_ShouldReturnDifferentKey(
        string header,
        string firstValue,
        string secondValue
    )
    {
        var withoutHint = BuildKey([]);
        var first = BuildKey(new() { [header] = firstValue });
        var second = BuildKey(new() { [header] = secondValue });

        withoutHint.ShouldBe("ua:user-agent");
        first.ShouldNotBe(withoutHint);
        second.ShouldNotBe(withoutHint);
        second.ShouldNotBe(first);

        static string BuildKey(Dictionary<string, string?> headers) =>
            ParserExtensions.BuildCacheKey("ua", "user-agent", ClientHints.Create(headers));
    }
}
