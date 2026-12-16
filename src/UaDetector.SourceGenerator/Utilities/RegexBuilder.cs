using System.Text.RegularExpressions;
using UaDetector.SourceGenerator.Models;
using UaDetector.Utilities;

namespace UaDetector.SourceGenerator.Utilities;

public static class RegexBuilder
{
    private const string OptionsType = "global::System.Text.RegularExpressions.RegexOptions";
    private const string IgnoreCase = $"{OptionsType}.IgnoreCase";
    private const string ExplicitCapture = $"{OptionsType}.ExplicitCapture";
    private const string Compiled = $"{OptionsType}.Compiled";

    private static readonly Regex DigitOverlapRegex = new(
        @"(?<!\\)\\d\+(?=\[[^\]^]*\\d[^\]^]*\][+*])",
        RegexOptions.Compiled
    );

    public static string BuildRegexFieldDeclaration(
        string methodName,
        string pattern,
        bool isCompiled
    )
    {
        var fullPattern = BuildPattern(pattern);
        var escapedPattern = EscapeForVerbatimString(fullPattern);

        return $"""
            private static readonly global::UaDetector.Utilities.LazyRegex {methodName} = 
                    new global::UaDetector.Utilities.LazyRegex(
                        @"{escapedPattern}", 
                        {GetRegexOptions(isCompiled)});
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

        var sb = new IndentedStringBuilder();
        sb.AppendLine(
            $"private static readonly global::UaDetector.Utilities.RegexChunks {fieldName} ="
        );
        sb.Indent().Indent();
        AppendRegexChunks(sb, patterns, !isLiteMode, ";");
        sb.Unindent().AppendLine();
        sb.AppendLine(
            $"{regexChunksProperty.PropertyAccessibility.ToSyntaxString()} static partial global::UaDetector.Utilities.RegexChunks {regexChunksProperty.PropertyName} => {fieldName};"
        );

        return sb.ToString().TrimEnd();
    }

    public static void AppendRegexChunks(
        IndentedStringBuilder sb,
        IEnumerable<(int Index, string Pattern)> patterns,
        bool isCompiled,
        string terminator
    )
    {
        sb.AppendLine("new global::UaDetector.Utilities.RegexChunks(").AppendLine("[").Indent();

        foreach (var (startIndex, pattern) in BuildChunks(patterns, GetMaxChunkLength(isCompiled)))
        {
            sb.AppendLine("new global::UaDetector.Utilities.RegexChunk(")
                .Indent()
                .AppendLine($"{startIndex},")
                .AppendLine("new global::UaDetector.Utilities.LazyRegex(")
                .Indent()
                .AppendLine($"@\"{EscapeForVerbatimString(BuildPattern(pattern))}\",")
                .AppendLine($"{GetChunkRegexOptions(isCompiled)})),")
                .Unindent()
                .Unindent();
        }

        sb.Unindent().AppendLine($"]){terminator}");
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
        return RegexPatterns.WithPrefix(RemoveDigitOverlap(pattern));
    }

    // Turns patterns such as "\d+[.\d]+" into "\d[.\d]+". Both match the same text, but the overlapping
    // digits in the first one cause excessive backtracking.
    private static string RemoveDigitOverlap(string pattern)
    {
        return DigitOverlapRegex.Replace(pattern, @"\d");
    }

    private static string EscapeForVerbatimString(this string input)
    {
        return input.Replace("\"", "\"\"");
    }

    // Chunks are limited by pattern length rather than regex count, as a few very long patterns
    // (e.g. in mobiles.json) make count-based chunks slower than no chunks at all.
    // Compiled regexes are fastest with small chunks, interpreted ones with large ones.
    private static int GetMaxChunkLength(bool isCompiled) => isCompiled ? 512 : 1024;

    private static string GetRegexOptions(bool isCompiled)
    {
        return isCompiled ? $"{IgnoreCase} |\n            {Compiled}" : IgnoreCase;
    }

    // Chunks are only tested for a match, so capturing groups would be wasted work.
    private static string GetChunkRegexOptions(bool isCompiled)
    {
        const string options = $"{IgnoreCase} | {ExplicitCapture}";

        return isCompiled ? $"{options} | {Compiled}" : options;
    }
}
