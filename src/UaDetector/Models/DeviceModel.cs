using UaDetector.Abstractions.Enums;
using UaDetector.Utilities;

namespace UaDetector.Models;

internal sealed class DeviceModel : IRegexRule
{
    public required LazyRegex Regex { get; init; }
    public DeviceType? Type { get; init; }
    public string? Brand { get; init; }
    public string? Name { get; init; }
}
