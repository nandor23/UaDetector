using System.Text.RegularExpressions;

namespace UaDetector.Models;

internal interface IRegexRule
{
    Regex Regex { get; }
}
