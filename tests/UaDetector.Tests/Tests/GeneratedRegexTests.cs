using System.Reflection;
using System.Text.RegularExpressions;
using Shouldly;
using UaDetector.Utilities;

namespace UaDetector.Tests.Tests;

public class GeneratedRegexTests
{
    // Regexes are created on first use, so an invalid one would otherwise only fail at runtime.
    [Test]
    public void GeneratedRegexes_ShouldBeValid()
    {
        var fields = typeof(UaDetector)
            .Assembly.GetTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.NonPublic))
            .Where(field => field.FieldType == typeof(LazyRegex))
            .ToList();

        fields.ShouldNotBeEmpty();

        foreach (var field in fields)
        {
            var regex = (LazyRegex)field.GetValue(null)!;

            // Chunks use ExplicitCapture, which does not support references to unnamed groups.
            Should.NotThrow(
                () => new Regex(regex.ToString(), RegexOptions.ExplicitCapture),
                $"{field.DeclaringType?.Name}.{field.Name}"
            );
        }
    }
}
