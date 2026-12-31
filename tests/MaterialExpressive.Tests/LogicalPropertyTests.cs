using System.Text.RegularExpressions;

namespace MaterialExpressive.Tests;

/// <summary>
/// Mirrors NetWasm.UI.Kit's <c>LogicalPropertyTests</c>: components and docs showcase must use logical utilities
/// (ms-, pe-, start-, text-start, rounded-s, border-e...) instead of physical left/right ones, and any horizontal
/// <c>translate-x-*</c> must have an <c>rtl:</c> counterpart.
/// </summary>
public sealed class LogicalPropertyTests
{
    private static readonly string RepoRoot = ManifestTests.FindRepoRoot();

    private static readonly Regex Physical = new(
        @"^-?(?:(?:scroll-)?[mp][lr]-|(?:left|right)-(?:[0-9]|px|full|auto|\[)|text-(?:left|right)$|rounded-(?:[lr]|[tb][lr])(?:-|$)|border-[lr](?:-|$)|(?:float|clear)-(?:left|right)$|space-x-)",
        RegexOptions.CultureInvariant);

    private static readonly Regex TranslateX = new(@"^-?translate-x-", RegexOptions.CultureInvariant);

    [Test]
    public async Task AllComponentsAndDocsUseLogicalUtilitiesOnly()
    {
        var roots = new[]
        {
            Path.Combine(RepoRoot, "src", "Components"),
            Path.Combine(RepoRoot, "samples", "MaterialExpressive.Docs"),
        };

        var violations = new List<string>();
        foreach (var root in roots)
        {
            foreach (var file in Directory.GetFiles(root, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".nwui", StringComparison.Ordinal) || f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".css", StringComparison.Ordinal))
                .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                    && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                    && !f.Contains($"{Path.DirectorySeparatorChar}Components{Path.DirectorySeparatorChar}UI{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
                .OrderBy(f => f, StringComparer.Ordinal))
            {
                var rel = Path.GetRelativePath(RepoRoot, file).Replace('\\', '/');
                var tokens = Tokens(File.ReadAllText(file)).ToList();

                var physical = tokens.Where(t => Physical.IsMatch(t.Utility)).Select(t => t.Raw).Distinct().ToList();
                if (physical.Count > 0)
                {
                    violations.Add($"{rel} uses physical utilities: {string.Join(", ", physical)}");
                }

                var translates = tokens.Where(t => TranslateX.IsMatch(t.Utility)).ToList();
                if (translates.Count > 0 && !translates.Any(t => t.Variants.Contains("rtl:", StringComparison.Ordinal)))
                {
                    violations.Add($"{rel} uses horizontal translate ({translates[0].Raw}) without rtl: counterpart");
                }
            }
        }

        await Assert.That(violations).IsEmpty();
    }

    [Test]
    [Arguments("ml-2")]
    [Arguments("-mr-1")]
    [Arguments("hover:pl-4")]
    [Arguments("[&>button]:text-left")]
    [Arguments("rounded-tl-md")]
    [Arguments("border-r")]
    [Arguments("left-0")]
    [Arguments("right-[3px]")]
    [Arguments("-space-x-3")]
    public async Task FlagsPhysicalUtilities(string token)
    {
        var parsed = Tokens(token).Single();
        await Assert.That(Physical.IsMatch(parsed.Utility)).IsTrue();
    }

    [Test]
    [Arguments("ms-2")]
    [Arguments("ps-5")]
    [Arguments("text-start")]
    [Arguments("rounded-md")]
    [Arguments("border")]
    [Arguments("start-0")]
    [Arguments("end-0")]
    [Arguments("px-3")]
    public async Task AllowsLogicalUtilities(string token)
    {
        var parsed = Tokens(token).Single();
        await Assert.That(Physical.IsMatch(parsed.Utility)).IsFalse();
    }

    private static IEnumerable<(string Raw, string Variants, string Utility)> Tokens(string text)
    {
        foreach (var raw in text.Split([' ', '\t', '\r', '\n', '"', '\'', '`', '(', ')', ',', ';', '{', '}'], StringSplitOptions.RemoveEmptyEntries))
        {
            var depth = 0;
            var split = -1;
            for (var i = 0; i < raw.Length; i++)
            {
                switch (raw[i])
                {
                    case '[': depth++; break;
                    case ']': depth--; break;
                    case ':' when depth == 0: split = i; break;
                }
            }

            yield return (raw, raw[..(split + 1)], raw[(split + 1)..].TrimStart('!'));
        }
    }
}
