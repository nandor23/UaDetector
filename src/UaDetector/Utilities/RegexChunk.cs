namespace UaDetector.Utilities;

internal readonly struct RegexChunk
{
    public RegexChunk(int startIndex, LazyRegex regex)
    {
        StartIndex = startIndex;
        Regex = regex;
    }

    public int StartIndex { get; }

    public LazyRegex Regex { get; }
}
