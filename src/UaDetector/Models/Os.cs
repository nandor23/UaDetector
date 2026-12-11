using System.Text.RegularExpressions;

namespace UaDetector.Models;

internal sealed class Os : IRegexRule
{
    public required Regex Regex { get; init; }
    public required string Name { get; init; }
    public string? Version { get; init; }
    public IReadOnlyList<OsVersion>? Versions { get; init; }
}
