using BenchmarkDotNet.Attributes;
using UaDetector.Parsers;

namespace UaDetector.Benchmarks;

[MemoryDiagnoser]
public class UaDetectorBenchmark
{
    private string[] _userAgents = null!;
    private UaDetector _uaDetector = null!;
    private OsParser _osParser = null!;
    private BrowserParser _browserParser = null!;
    private ClientParser _clientParser = null!;
    private BotParser _botParser = null!;

    [GlobalSetup]
    public void Setup()
    {
        _userAgents = TestUserAgents.All;
        _uaDetector = new UaDetector();
        _osParser = new OsParser();
        _browserParser = new BrowserParser();
        _clientParser = new ClientParser();
        _botParser = new BotParser();

        // Warm up - trigger regex compilation
        _uaDetector.TryParse("uadetector-warmup", out _);
    }

    [Benchmark(OperationsPerInvoke = TestUserAgents.Count)]
    public void UaDetector_TryParse()
    {
        foreach (var ua in _userAgents)
        {
            _uaDetector.TryParse(ua, out _);
        }
    }

    [Benchmark(OperationsPerInvoke = TestUserAgents.Count)]
    public void OsParser_TryParse()
    {
        foreach (var ua in _userAgents)
        {
            _osParser.TryParse(ua, out _);
        }
    }

    [Benchmark(OperationsPerInvoke = TestUserAgents.Count)]
    public void BrowserParser_TryParse()
    {
        foreach (var ua in _userAgents)
        {
            _browserParser.TryParse(ua, out _);
        }
    }

    [Benchmark(OperationsPerInvoke = TestUserAgents.Count)]
    public void ClientParser_TryParse()
    {
        foreach (var ua in _userAgents)
        {
            _clientParser.TryParse(ua, out _);
        }
    }

    [Benchmark(OperationsPerInvoke = TestUserAgents.Count)]
    public void BotParser_TryParse()
    {
        foreach (var ua in _userAgents)
        {
            _botParser.TryParse(ua, out _);
        }
    }

    [Benchmark(OperationsPerInvoke = TestUserAgents.Count)]
    public void BotParser_IsBot()
    {
        foreach (var ua in _userAgents)
        {
            _botParser.IsBot(ua);
        }
    }
}
