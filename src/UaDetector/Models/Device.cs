using UaDetector.Abstractions.Enums;
using UaDetector.Utilities;

namespace UaDetector.Models;

internal sealed class Device : IRegexRule
{
    public required LazyRegex Regex { get; init; }
    public required string Brand { get; init; }
    public DeviceType? Type { get; init; }
    public string? Model { get; init; }
    public IReadOnlyList<DeviceModel>? ModelVariants { get; init; }
    public RegexChunks? ModelChunks { get; init; }
}
