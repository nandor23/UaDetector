namespace UaDetector.Utilities;

// Shared by UaDetector and UaDetector.SourceGenerator.
internal static class RegexPatterns
{
    // Uses a lookbehind for faster matching, so Match.Value and Match.Index
    // don't include the prefix character.
    public static string WithPrefix(string pattern)
    {
        return $"(?<=^|[^A-Z0-9_-]|[^A-Z0-9-]_|sprd-|MZ-)(?:{pattern})";
    }
}
