using System.Text.RegularExpressions;

namespace UaDetector.Models;

internal sealed class Client : IRegexRule
{
    public required Regex Regex { get; init; }
    public required string Name { get; init; }
    public string? Version { get; init; }
}
