using Microsoft.CodeAnalysis.Testing;
using UaDetector.SourceGenerator.Analyzers;

namespace UaDetector.SourceGenerator.Tests.Tests.Analyzers;

public class RegexChunksAnalyzerTests
{
    [Test]
    public async Task ReportDiagnostic_WhenRegexSourceAttributeIsMissing()
    {
        const string sourceCode = """
            using System.Collections.Frozen;
            using UaDetector.Attributes;
            using UaDetector.Utilities;

            namespace UaDetector;

            internal static partial class Parser
            {
                [RegexChunks]
                private static partial RegexChunks Chunks { get; }
            }
            """;

        const string attributeCode = """
            namespace UaDetector.Attributes;

            using System;

            [AttributeUsage(AttributeTargets.Property)]
            internal sealed class RegexChunksAttribute : Attribute;
            """;

        const string regexChunksCode = """
            namespace UaDetector.Utilities;

            internal sealed class RegexChunks;
            """;

        var test = new Helpers.AnalyzerTest<RegexChunksAnalyzer>
        {
            TestState =
            {
                Sources = { sourceCode, attributeCode, regexChunksCode },
                ExpectedDiagnostics =
                {
                    DiagnosticResult
                        .CompilerError("CS9248")
                        .WithSpan(10, 40, 10, 46)
                        .WithArguments("UaDetector.Parser.Chunks"),
                    DiagnosticResult.CompilerError("UAD004").WithSpan(10, 40, 10, 46),
                },
            },
        };

        await test.RunAsync();
    }
}
