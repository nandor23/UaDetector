namespace UaDetector.DocsGenerator;

internal static class ReadmeGenerator
{
    public static void Update()
    {
        var readmePath = FindReadme();
        var originalReadme = File.ReadAllText(readmePath);
        var readme = originalReadme;

        foreach (var (marker, names) in SupportedLists.All)
        {
            readme = ReplaceSection(readme, marker, BuildSection(names));
        }

        if (readme == originalReadme)
        {
            Console.WriteLine("README.md unchanged");
            return;
        }

        readme = ReplaceSection(readme, "LAST-UPDATED", DateTime.Today.ToString("yyyy-MM-dd"));
        File.WriteAllText(readmePath, readme);
        Console.WriteLine("README.md updated");
    }

    private static string FindReadme()
    {
        for (
            var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
            directory is not null;
            directory = directory.Parent
        )
        {
            var readmePath = Path.Combine(directory.FullName, "README.md");

            if (File.Exists(readmePath))
            {
                return readmePath;
            }
        }

        throw new FileNotFoundException("Could not locate README.md");
    }

    private static string BuildSection(IEnumerable<string> names)
    {
        // Names such as "Microsoft Office $1" are templates. Several rules can share a name.
        var items = names
            .Where(name => !name.Contains('$'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return $"\n\n**{items.Count}** supported\n\n{string.Join(", ", items)}\n\n";
    }

    /// <summary>
    /// Replaces the text between a pair of <c>&lt;!-- marker --&gt;</c> comments.
    /// </summary>
    private static string ReplaceSection(string readme, string marker, string content)
    {
        var comment = $"<!-- {marker} -->";
        var start = readme.IndexOf(comment, StringComparison.Ordinal);
        var end = readme.LastIndexOf(comment, StringComparison.Ordinal);

        if (start == end)
        {
            throw new InvalidOperationException($"README.md needs a pair of '{comment}' markers");
        }

        return readme[..(start + comment.Length)] + content + readme[end..];
    }
}
