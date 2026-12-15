using System.Text.RegularExpressions;
using Shouldly;
using UaDetector.Utilities;

namespace UaDetector.Tests.Tests.Utilities;

public class LazyRegexTests
{
    [Test]
    public void Constructor_WhenPatternIsInvalid_ShouldNotThrowUntilUsed()
    {
        var regex = new LazyRegex("(", RegexOptions.None);

        Should.Throw<ArgumentException>(() => regex.IsMatch("input"));
    }

    [Test]
    public void Match_ShouldUsePatternAndOptions()
    {
        var regex = new LazyRegex("version/([0-9]+)", RegexOptions.IgnoreCase);

        regex.IsMatch("Version/12").ShouldBeTrue();
        regex.IsMatch("Version").ShouldBeFalse();
        regex.Match("Version/12").Groups[1].Value.ShouldBe("12");
    }
}
