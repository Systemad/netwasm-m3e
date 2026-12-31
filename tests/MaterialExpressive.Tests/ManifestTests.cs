using System.Text.Json;
using System.Text.RegularExpressions;

namespace MaterialExpressive.Tests;

public sealed class ManifestTests
{
    private static readonly string RepoRoot = FindRepoRoot();
    private static readonly string ComponentsDir = Path.Combine(RepoRoot, "src", "Components");

    [Test]
    public async Task RegistryJsonDeclaresExpectedMetadata()
    {
        var registryPath = Path.Combine(ComponentsDir, "registry.json");
        await Assert.That(File.Exists(registryPath)).IsTrue();

        using var doc = JsonDocument.Parse(File.ReadAllText(registryPath));
        var root = doc.RootElement;
        await Assert.That(root.GetProperty("namespace").GetString()).IsEqualTo("MaterialExpressive");
        await Assert.That(root.GetProperty("nwUi").GetString()).IsEqualTo("[0.24.0, 0.25.0)");
    }

    [Test]
    public async Task ComponentManifestsMatchFoldersNamespacesAndLogicalClasses()
    {
        var componentDirs = Directory.GetDirectories(ComponentsDir).OrderBy(d => d, StringComparer.Ordinal).ToList();
        await Assert.That(componentDirs.Count).IsGreaterThan(0);

        foreach (var dir in componentDirs)
        {
            var title = Path.GetFileName(dir);
            var manifestPath = Path.Combine(dir, "component.json");
            await Assert.That(File.Exists(manifestPath)).IsTrue();

            using var doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
            var root = doc.RootElement;

            await Assert.That(root.GetProperty("name").GetString()).IsEqualTo(title.ToLowerInvariant());
            await Assert.That(root.GetProperty("title").GetString()).IsEqualTo(title);
            await Assert.That(string.IsNullOrWhiteSpace(root.GetProperty("description").GetString())).IsFalse();

            var listed = root.GetProperty("files").EnumerateArray().Select(f => f.GetString()!).OrderBy(f => f, StringComparer.Ordinal).ToList();
            var actual = Directory.GetFiles(dir).Select(Path.GetFileName).Where(f => f != "component.json").OrderBy(f => f, StringComparer.Ordinal).ToList();
            await Assert.That(listed.SequenceEqual(actual)).IsTrue();

            var nuget = root.GetProperty("dependencies").GetProperty("nuget").EnumerateArray().Select(n => n.GetString()).ToList();
            await Assert.That(nuget.Contains("NwUi")).IsTrue();

            foreach (var file in listed)
            {
                var text = File.ReadAllText(Path.Combine(dir, file));
                var hasNamespace = text.Contains("@namespace MaterialExpressive\n", StringComparison.Ordinal)
                    || text.Contains("@namespace MaterialExpressive\r\n", StringComparison.Ordinal)
                    || text.Contains("namespace MaterialExpressive;", StringComparison.Ordinal);
                await Assert.That(hasNamespace).IsTrue();

                // Enforce logical CSS properties (no physical left/right margins, paddings, insets, or space-x).
                var physicalMatch = Regex.Match(text, @"\b(?:-?ml-|-?mr-|-?pl-|-?pr-|-?left-|-?right-|-?space-x-|text-left|text-right)\w*");
                await Assert.That(physicalMatch.Success).IsFalse();
            }
        }
    }

    internal static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "MaterialExpressive.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException("Could not find MaterialExpressive.slnx above " + AppContext.BaseDirectory);
    }
}
