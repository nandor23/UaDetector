using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace UaDetector.Utilities;

internal static class RegexBuilder
{
    public static Regex BuildRegex([StringSyntax(StringSyntaxAttribute.Regex)] string pattern)
    {
        return new Regex(
            RegexPatterns.WithPrefix(pattern),
            RegexOptions.IgnoreCase | RegexOptions.Compiled
        );
    }
}
