using UaDetector.Utilities;

namespace UaDetector.Models;

internal sealed class OsVersion
{
    public required LazyRegex Regex { get; init; }
    public required string Version { get; init; }
}
