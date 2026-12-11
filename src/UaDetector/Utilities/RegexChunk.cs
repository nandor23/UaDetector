using System.Text.RegularExpressions;

namespace UaDetector.Utilities;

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
