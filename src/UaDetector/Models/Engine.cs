using UaDetector.Utilities;

namespace UaDetector.Models;

internal sealed class Engine : IRegexRule
{
    public required LazyRegex Regex { get; init; }
    public required string Name { get; init; }
}
