using UaDetector.Utilities;

namespace UaDetector.Models;

internal sealed class Os : IRegexRule
{
    public required LazyRegex Regex { get; init; }
    public required string Name { get; init; }
    public string? Version { get; init; }
    public IReadOnlyList<OsVersion>? Versions { get; init; }
}
