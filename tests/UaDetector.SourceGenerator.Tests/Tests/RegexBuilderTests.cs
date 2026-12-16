using UaDetector.SourceGenerator.Utilities;

namespace UaDetector.SourceGenerator.Tests.Tests;

public class RegexBuilderTests
{
    [Test]
    public async Task BuildChunks_ShouldGroupPatternsByLength()
    {
        (int, string)[] patterns = [(0, "aaa"), (1, "bbb"), (2, "cccccccc"), (3, "d"), (4, "e")];

        var chunks = RegexBuilder.BuildChunks(patterns, maxChunkLength: 6);

        await Assert.That(chunks).IsEquivalentTo([(0, "aaa|bbb"), (2, "cccccccc"), (3, "d|e")]);
    }

    [Test]
    public async Task BuildChunks_WhenEntryHasMultiplePatterns_ShouldStartAtEntryIndex()
    {
        (int, string)[] patterns = [(0, "aaa"), (1, "bbb"), (1, "ccc")];

        var chunks = RegexBuilder.BuildChunks(patterns, maxChunkLength: 4);

        await Assert.That(chunks).IsEquivalentTo([(0, "aaa"), (1, "bbb"), (1, "ccc")]);
    }

    [Test]
    [Arguments(@"Chrome/(\d+[.\d]+)", @"Chrome/(\d[.\d]+)")]
    [Arguments(@"Android (\d+[.\d]*)", @"Android (\d[.\d]*)")]
    [Arguments(@"iPad/(\d+[_.\d]*)", @"iPad/(\d[_.\d]*)")]
    [Arguments(@"iPad(\d+[\,\d]*)", @"iPad(\d[\,\d]*)")]
    [Arguments(@"\d+[.\d]", @"\d+[.\d]")]
    public async Task BuildPattern_ShouldSimplifyVersionPatterns(string pattern, string expected)
    {
        await Assert.That(RegexBuilder.BuildPattern(pattern)).EndsWith($"(?:{expected})");
    }
}
