using UaDetector.Utilities;

namespace UaDetector.Models;

internal interface IRegexRule
{
    LazyRegex Regex { get; }
}
