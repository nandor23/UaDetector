using UaDetector.SourceGenerator.Models;
using UaDetector.Utilities;

namespace UaDetector.SourceGenerator.Utilities;

public static class RegexBuilder
{
    public static string BuildRegexFieldDeclaration(
        string methodName,
        string pattern,
        bool isLiteMode
    )
    {
        var fullPattern = BuildPattern(pattern);
        var escapedPattern = EscapeForVerbatimString(fullPattern);

        return $"""
            private static readonly global::System.Text.RegularExpressions.Regex {methodName} = 
                    new global::System.Text.RegularExpressions.Regex(
                        @"{escapedPattern}", 
                        {GetRegexOptions(isLiteMode)});
            """;
    }

    public static string? BuildRegexChunksFieldDeclaration(
        RegexChunksProperty? regexChunksProperty,
        IEnumerable<(int Index, string Pattern)> patterns,
        bool isLiteMode
    )
    {
        if (regexChunksProperty == null)
        {
            return null;
        }

        var fieldName = $"_{regexChunksProperty.PropertyName}";
        var regexOptions = GetRegexOptions(isLiteMode, separator: " ");

        var sb = new IndentedStringBuilder();
        sb.AppendLine(
            $"private static readonly global::UaDetector.Utilities.RegexChunks {fieldName} ="
        );
        sb.Indent()
            .Indent()
            .AppendLine("new global::UaDetector.Utilities.RegexChunks(")
            .AppendLine("[");
        sb.Indent();

        foreach (var (startIndex, pattern) in BuildChunks(patterns, GetMaxChunkLength(isLiteMode)))
        {
            sb.AppendLine("new global::UaDetector.Utilities.RegexChunk(")
                .Indent()
                .AppendLine($"{startIndex},")
                .AppendLine("new global::System.Text.RegularExpressions.Regex(")
                .Indent()
                .AppendLine($"@\"{EscapeForVerbatimString(BuildPattern(pattern))}\",")
                .AppendLine($"{regexOptions})),")
                .Unindent()
                .Unindent();
        }

        sb.Unindent().AppendLine("]);").Unindent().AppendLine();
        sb.AppendLine(
            $"{regexChunksProperty.PropertyAccessibility.ToSyntaxString()} static partial global::UaDetector.Utilities.RegexChunks {regexChunksProperty.PropertyName} => {fieldName};"
        );

        return sb.ToString().TrimEnd();
    }

    // A pattern longer than the limit forms a chunk on its own.
    public static IReadOnlyList<(int StartIndex, string Pattern)> BuildChunks(
        IEnumerable<(int Index, string Pattern)> patterns,
        int maxChunkLength
    )
    {
        var chunks = new List<(int StartIndex, string Pattern)>();
        var chunkPatterns = new List<string>();
        int chunkStartIndex = 0;
        int chunkLength = 0;

        foreach (var (index, pattern) in patterns)
        {
            if (chunkPatterns.Count > 0 && chunkLength + pattern.Length > maxChunkLength)
            {
                chunks.Add((chunkStartIndex, string.Join("|", chunkPatterns)));
                chunkPatterns.Clear();
                chunkLength = 0;
            }

            if (chunkPatterns.Count == 0)
            {
                chunkStartIndex = index;
            }

            chunkPatterns.Add(pattern);
            chunkLength += pattern.Length;
        }

        if (chunkPatterns.Count > 0)
        {
            chunks.Add((chunkStartIndex, string.Join("|", chunkPatterns)));
        }

        return chunks;
    }

    public static string BuildPattern(string pattern)
    {
        return RegexPatterns.WithPrefix(pattern);
    }

    private static string EscapeForVerbatimString(this string input)
    {
        return input.Replace("\"", "\"\"");
    }

    // Chunks are limited by pattern length rather than regex count, as a few very long patterns
    // (e.g. in mobiles.json) make count-based chunks slower than no chunks at all.
    // Compiled regexes are fastest with small chunks, interpreted ones (lite mode) with large ones.
    private static int GetMaxChunkLength(bool isLiteMode) => isLiteMode ? 1024 : 512;

    private static string GetRegexOptions(bool isLiteMode, string separator = "\n            ")
    {
        const string ignoreCase = "global::System.Text.RegularExpressions.RegexOptions.IgnoreCase";
        const string compiled = "global::System.Text.RegularExpressions.RegexOptions.Compiled";

        return isLiteMode ? ignoreCase : $"{ignoreCase} |{separator}{compiled}";
    }
}
