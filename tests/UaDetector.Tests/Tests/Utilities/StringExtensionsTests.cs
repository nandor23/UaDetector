using Shouldly;
using UaDetector.Utilities;

namespace UaDetector.Tests.Tests.Utilities;

public class StringExtensionsTests
{
    [Test]
    [MethodDataSource(nameof(CollapseSpacesTestData))]
    public void CollapseSpaces_WithExtraSpaces_ReturnsCollapsedString(string input, string output)
    {
        input.CollapseSpaces().ShouldBe(output);
    }

    [Test]
    [MethodDataSource(nameof(RemoveSpacesTestData))]
    public void RemoveSpaces_WithSpaces_ReturnsStringWithoutSpaces(string input, string output)
    {
        input.RemoveSpaces().ShouldBe(output);
    }

    [Test]
    [Arguments("Hello", 4, "Hell")]
    [Arguments("Hello", 5, "Hello")]
    [Arguments("Hello", 6, "Hello")]
    public void Truncate_ReturnsAtMostMaxLengthCharacters(
        string input,
        int maxLength,
        string output
    )
    {
        input.Truncate(maxLength).ShouldBe(output);
    }

    public static IEnumerable<Func<(string, string)>> CollapseSpacesTestData()
    {
        yield return () => ("Hello World", "Hello World");
        yield return () => ("Hello World ", "Hello World");
        yield return () => ("Hello World  ", "Hello World");
        yield return () => (" Hello World", "Hello World");
        yield return () => ("  Hello World", "Hello World");
        yield return () => (" Hello   World   ", "Hello World");
        yield return () => ("   ", "");
        yield return () => ("", "");
    }

    public static IEnumerable<Func<(string, string)>> RemoveSpacesTestData()
    {
        yield return () => ("Hello World", "HelloWorld");
        yield return () => ("Hello World ", "HelloWorld");
        yield return () => ("Hello World  ", "HelloWorld");
        yield return () => (" Hello World", "HelloWorld");
        yield return () => ("  Hello World", "HelloWorld");
        yield return () => (" Hello   World   ", "HelloWorld");
    }
}
