using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using UaDetector.Models;

namespace UaDetector.Utilities;

// Each chunk combines the regexes of consecutive list entries. When a chunk does not match,
// none of its entries can, so their regexes are skipped.
internal sealed class RegexChunks
{
    private readonly RegexChunk[] _chunks;

    public RegexChunks(RegexChunk[] chunks)
    {
        _chunks = chunks;
    }

    // Returns the index of the first entry that can match, or -1 when none can.
    private int FindStartIndex(string userAgent)
    {
        foreach (var chunk in _chunks)
        {
            if (chunk.Regex.IsMatch(userAgent))
            {
                return chunk.StartIndex;
            }
        }

        return -1;
    }

    public bool IsMatch(string userAgent) => FindStartIndex(userAgent) >= 0;

    public bool TryMatch<T>(
        IReadOnlyList<T> rules,
        string userAgent,
        [NotNullWhen(true)] out T? rule,
        [NotNullWhen(true)] out Match? match
    )
        where T : class, IRegexRule
    {
        var startIndex = FindStartIndex(userAgent);

        if (startIndex >= 0)
        {
            for (int i = startIndex; i < rules.Count; i++)
            {
                match = rules[i].Regex.Match(userAgent);

                if (match.Success)
                {
                    rule = rules[i];
                    return true;
                }
            }
        }

        rule = null;
        match = null;
        return false;
    }
}

internal readonly struct RegexChunk
{
    public RegexChunk(int startIndex, Regex regex)
    {
        StartIndex = startIndex;
        Regex = regex;
    }

    public int StartIndex { get; }

    public Regex Regex { get; }
}
