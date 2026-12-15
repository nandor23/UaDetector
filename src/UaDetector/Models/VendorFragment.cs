using UaDetector.Utilities;

namespace UaDetector.Models;

internal sealed class VendorFragment
{
    public required string Brand { get; init; }
    public required IReadOnlyList<LazyRegex> Regexes { get; init; }
}
