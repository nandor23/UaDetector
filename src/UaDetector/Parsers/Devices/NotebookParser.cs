using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using UaDetector.Attributes;
using UaDetector.Models;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Devices;

internal sealed partial class NotebookParser : DeviceParserBase
{
    [RegexSource("Resources/Devices/notebooks.json")]
    private static partial IReadOnlyList<Device> Notebooks { get; }

    [RegexChunks]
    private static partial RegexChunks Chunks { get; }

    private static readonly Regex FbmdRegex;

    static NotebookParser()
    {
        FbmdRegex = RegexBuilder.BuildRegex("FBMD/");
    }

    public override bool TryParse(
        string userAgent,
        string restoredUserAgent,
        [NotNullWhen(true)] out DeviceInfoInternal? result
    )
    {
        if (FbmdRegex.IsMatch(userAgent))
        {
            TryParse(restoredUserAgent, Notebooks, Chunks, out result);
        }
        else
        {
            result = null;
        }

        return result is not null;
    }
}
