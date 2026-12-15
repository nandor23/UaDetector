using System.Text.RegularExpressions;

namespace UaDetector.Utilities;

internal sealed class LazyRegex(string pattern, RegexOptions options)
{
    private readonly Lazy<Regex> _regex = new(() => new Regex(pattern, options));

    public Match Match(string input) => _regex.Value.Match(input);

    public bool IsMatch(string input) => _regex.Value.IsMatch(input);

    public override string ToString() => _regex.Value.ToString();
}
