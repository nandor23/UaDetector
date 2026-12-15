using UaDetector.Abstractions.Enums;
using UaDetector.Utilities;

namespace UaDetector.Models;

internal sealed class Bot : IRegexRule
{
    public required LazyRegex Regex { get; init; }
    public required string Name { get; init; }
    public BotCategory? Category { get; init; }
    public string? Url { get; init; }
    public BotProducer? Producer { get; init; }
}
