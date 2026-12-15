using UaDetector.Utilities;

namespace UaDetector.Models;

internal sealed class Client : IRegexRule
{
    public required LazyRegex Regex { get; init; }
    public required string Name { get; init; }
    public string? Version { get; init; }
}
