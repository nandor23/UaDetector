using System.Text.Json;
using UaDetector;

var userAgents = LoadUserAgents();
var builder = WebApplication.CreateBuilder(args);

var memoryBefore = GetMemory();

builder.Services.AddUaDetector();

var app = builder.Build();

// Wait until warm-up has finished
await Task.Delay(TimeSpan.FromSeconds(20));

PrintMemoryUsed("at startup");

var uaDetector = app.Services.GetRequiredService<IUaDetector>();

foreach (var userAgent in userAgents)
{
    uaDetector.TryParse(userAgent, out _);
}

PrintMemoryUsed($"after parsing {userAgents.Length} different user agents");

// Keep the user agents in memory, so that they don't affect the difference
GC.KeepAlive(userAgents);

void PrintMemoryUsed(string description)
{
    var memoryUsed = (GetMemory() - memoryBefore) / 1024.0 / 1024.0;

    Console.WriteLine($"Memory used {description}: {memoryUsed:F2} MB");
}

static long GetMemory()
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();

    return GC.GetTotalMemory(true);
}

static string[] LoadUserAgents()
{
    var directory = Path.Combine(AppContext.BaseDirectory, "Fixtures");
    var userAgents = new HashSet<string>();

    foreach (var path in Directory.EnumerateFiles(directory, "*.json", SearchOption.AllDirectories))
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));

        foreach (var fixture in document.RootElement.EnumerateArray())
        {
            if (fixture.TryGetProperty("userAgent", out var userAgent))
            {
                userAgents.Add(userAgent.GetString()!);
            }
        }
    }

    return [.. userAgents];
}
