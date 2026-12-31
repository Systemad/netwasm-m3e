using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

// Generates conventional llmstxt.org documentation files:
//   - <out>/llms.txt          (index with grouped links and core conventions)
//   - <out>/guide.md          (agent guide: setup, styling, .nwui syntax, pitfalls, MCP usage)
//   - <out>/llms-full.txt     (complete single-file reference for all components)
//   - <out>/llms/<name>.md    (individual per-component Markdown docs)
var repoRoot = FindRepoRoot(Directory.GetCurrentDirectory());
var outDir = Path.Combine(repoRoot, "samples", "MaterialExpressive.Docs", "wwwroot");
var baseUrl = "https://systemad.github.io/material-expressive";

for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--out" && i + 1 < args.Length)
        outDir = Path.GetFullPath(args[++i]);
    else if (args[i] == "--base-url" && i + 1 < args.Length)
        baseUrl = args[++i].TrimEnd('/');
}

var componentsDir = Path.Combine(repoRoot, "src", "Components");
var pagesDir = Path.Combine(repoRoot, "samples", "MaterialExpressive.Docs", "Pages");
var appCsPath = Path.Combine(repoRoot, "samples", "MaterialExpressive.Docs", "App.cs");

var manifests = LoadManifests(componentsDir);
var groups = ParseSidebarGroups(File.ReadAllText(appCsPath));

var llmsDir = Path.Combine(outDir, "llms");
Directory.CreateDirectory(llmsDir);

// Clean stale per-component markdown files
foreach (var stale in Directory.GetFiles(llmsDir, "*.md"))
    File.Delete(stale);

var componentDocs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
var warnings = new List<string>();

foreach (var (name, manifest) in manifests.OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase))
{
    var pagePath = FindPageFile(pagesDir, name);
    var md = BuildComponentMarkdown(manifest, pagePath, baseUrl, warnings);
    componentDocs[name] = md;
    File.WriteAllText(Path.Combine(llmsDir, $"{name}.md"), md.Replace("\r\n", "\n"), new UTF8Encoding(false));
}

// Write /guide.md (agent guide, matching NetWasm.UI.Kit's AgentFiles convention)
var guideMd = BuildGuide(manifests.Count, baseUrl).Replace("\r\n", "\n");
File.WriteAllText(Path.Combine(outDir, "guide.md"), guideMd, new UTF8Encoding(false));

// Write /llms.txt (llmstxt.org index format)
var indexMd = BuildLlmsIndex(manifests, groups, baseUrl).Replace("\r\n", "\n");
File.WriteAllText(Path.Combine(outDir, "llms.txt"), indexMd, new UTF8Encoding(false));

// Write /llms-full.txt (single concatenated reference)
var fullMd = BuildLlmsFull(manifests, groups, componentDocs, guideMd, baseUrl).Replace("\r\n", "\n");
File.WriteAllText(Path.Combine(outDir, "llms-full.txt"), fullMd, new UTF8Encoding(false));

Console.WriteLine($"Generated guide.md ({guideMd.Length:N0} chars), llms.txt ({indexMd.Length:N0} chars), llms-full.txt ({fullMd.Length:N0} chars), and {componentDocs.Count} files in {llmsDir}");
foreach (var w in warnings)
    Console.WriteLine($"  [warn] {w}");

return 0;

static string FindRepoRoot(string start)
{
    var dir = new DirectoryInfo(start);
    while (dir is not null)
    {
        if (File.Exists(Path.Combine(dir.FullName, "global.json")) &&
            Directory.Exists(Path.Combine(dir.FullName, "src", "Components")))
            return dir.FullName;
        dir = dir.Parent;
    }
    throw new InvalidOperationException($"Could not locate repo root from '{start}'.");
}

static Dictionary<string, ComponentManifest> LoadManifests(string componentsDir)
{
    var result = new Dictionary<string, ComponentManifest>(StringComparer.OrdinalIgnoreCase);
    foreach (var jsonPath in Directory.GetFiles(componentsDir, "component.json", SearchOption.AllDirectories))
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(jsonPath));
        var root = doc.RootElement;
        var name = root.GetProperty("name").GetString()!;
        var title = root.TryGetProperty("title", out var t) ? t.GetString() ?? name : name;
        var desc = root.TryGetProperty("description", out var d) ? d.GetString() ?? "" : "";
        var files = root.TryGetProperty("files", out var f)
            ? f.EnumerateArray().Select(x => x.GetString()!).ToArray()
            : Array.Empty<string>();
        var nugetDeps = root.TryGetProperty("dependencies", out var deps) && deps.TryGetProperty("nuget", out var n)
            ? n.EnumerateArray().Select(x => x.GetString()!).ToArray()
            : Array.Empty<string>();
        var regDeps = root.TryGetProperty("registryDependencies", out var rd)
            ? rd.EnumerateArray().Select(x => x.GetString()!).ToArray()
            : Array.Empty<string>();

        result[name] = new ComponentManifest(name, title, desc, files, nugetDeps, regDeps);
    }
    return result;
}

static List<(string Category, List<(string RegistryName, string DisplayTitle)> Items)> ParseSidebarGroups(string appCs)
{
    var groups = new List<(string, List<(string, string)>)>();
    var groupRegex = new Regex(
        @"\(\s*""(?<cat>[^""]+)""\s*,\s*\[(?<body>[^\]]+)\]\s*\)",
        RegexOptions.Singleline);
    var itemRegex = new Regex(
        @"\(\s*""/(?<reg>[^""]+)""\s*,\s*""(?<title>[^""]+)""");

    foreach (Match gm in groupRegex.Matches(appCs))
    {
        var items = new List<(string, string)>();
        foreach (Match im in itemRegex.Matches(gm.Groups["body"].Value))
        {
            items.Add((im.Groups["reg"].Value, im.Groups["title"].Value));
        }
        if (items.Count > 0)
            groups.Add((gm.Groups["cat"].Value, items));
    }
    return groups;
}

static string? FindPageFile(string pagesDir, string registryName)
{
    if (registryName.Equals("mdtheme", StringComparison.OrdinalIgnoreCase))
        return Path.Combine(pagesDir, "ThemesPage.nwui");

    var expected = $"{registryName}page.nwui";
    return Directory.GetFiles(pagesDir, "*.nwui")
        .FirstOrDefault(p => Path.GetFileName(p).Equals(expected, StringComparison.OrdinalIgnoreCase));
}

static string BuildComponentMarkdown(
    ComponentManifest m,
    string? pagePath,
    string baseUrl,
    List<string> warnings)
{
    var sb = new StringBuilder();
    sb.AppendLine($"# {m.Title}");
    sb.AppendLine();
    sb.AppendLine($"> {m.Description}");
    sb.AppendLine();
    sb.AppendLine("## Install");
    sb.AppendLine();
    sb.AppendLine("```bash");
    sb.AppendLine($"dotnet nwui add @m3e/{m.Name}");
    sb.AppendLine("```");
    sb.AppendLine();

    var pageSlug = m.Name.Equals("mdtheme", StringComparison.OrdinalIgnoreCase) ? "themes" : m.Name;
    sb.AppendLine($"- **Registry ID:** `{m.Name}`");
    sb.AppendLine($"- **Live Demo:** {baseUrl}/{pageSlug}");
    if (m.Files.Length > 0)
        sb.AppendLine($"- **Files:** {string.Join(", ", m.Files.Select(f => $"`{f}`"))}");
    if (m.NugetDependencies.Length > 0)
        sb.AppendLine($"- **NuGet Dependencies:** {string.Join(", ", m.NugetDependencies.Select(d => $"`{d}`"))}");
    if (m.RegistryDependencies.Length > 0)
        sb.AppendLine($"- **Registry Dependencies:** {string.Join(", ", m.RegistryDependencies.Select(d => $"`{d}`"))}");
    sb.AppendLine();

    if (m.Name.Equals("mdtheme", StringComparison.OrdinalIgnoreCase))
    {
        AppendThemeReference(sb);
        return sb.ToString();
    }

    if (pagePath is null || !File.Exists(pagePath))
    {
        warnings.Add($"No docs page found for '{m.Name}'.");
        return sb.ToString();
    }

    var pageText = File.ReadAllText(pagePath);
    var sources = ParseSourceConstants(pageText);
    var examples = ParseExamples(pageText, sources);
    var apiTables = ParseApiTables(pageText);

    if (examples.Count == 0)
        warnings.Add($"{m.Name}: no code examples extracted from {Path.GetFileName(pagePath)}.");
    if (apiTables.Count == 0)
        warnings.Add($"{m.Name}: no API tables extracted from {Path.GetFileName(pagePath)}.");

    if (examples.Count > 0)
    {
        sb.AppendLine("## Examples");
        sb.AppendLine();
        foreach (var (exTitle, code) in examples)
        {
            sb.AppendLine($"### {exTitle}");
            sb.AppendLine();
            sb.AppendLine("```nwui");
            sb.AppendLine(code);
            sb.AppendLine("```");
            sb.AppendLine();
        }
    }

    if (apiTables.Count > 0)
    {
        sb.AppendLine("## API Reference");
        sb.AppendLine();
        foreach (var (tableTitle, rows) in apiTables)
        {
            sb.AppendLine($"### {tableTitle}");
            sb.AppendLine();
            sb.AppendLine("| Prop | Type | Default | Description |");
            sb.AppendLine("|------|------|---------|-------------|");
            foreach (var r in rows)
            {
                sb.AppendLine($"| `{EscapeMd(r.Prop)}` | `{EscapeMd(r.Type)}` | `{EscapeMd(r.Default)}` | {EscapeMd(r.Description)} |");
            }
            sb.AppendLine();
        }
    }

    return sb.ToString();
}

static void AppendThemeReference(StringBuilder sb)
{
    sb.AppendLine("## Dynamic Theme & Tokens");
    sb.AppendLine();
    sb.AppendLine("MaterialExpressive uses Material Design 3 (2025 Expressive spec) OKLCH CSS custom properties (`--m3-*`) defined in `src/Styles/m3.css` and generated dynamically via `MdTheme.GenerateCss(...)`.");
    sb.AppendLine();
    sb.AppendLine("### Supported Schemes (`MdTheme.Scheme`)");
    sb.AppendLine("- `tonal-spot` (default), `expressive`, `vibrant`, `fidelity`, `content`, `neutral`, `monochrome`, `fruit-salad`, `rainbow`");
    sb.AppendLine();
    sb.AppendLine("### Contrast & Motion");
    sb.AppendLine("- Contrast: `standard`, `medium`, `high`");
    sb.AppendLine("- Motion (`data-m3-motion`): `expressive`, `standard`");
    sb.AppendLine();
    sb.AppendLine("### Shared Spacing & Alignment Constants (`MdTokens.cs`)");
    sb.AppendLine("- `MdSpace`: `None` (`\"none\"`), `Xs` (`\"xs\"`), `Sm` (`\"sm\"`), `Md` (`\"md\"`), `Lg` (`\"lg\"`), `Xl` (`\"xl\"`)");
    sb.AppendLine("- `MdAlign`: `Start`, `Center`, `End`, `Stretch`, `Baseline`");
    sb.AppendLine("- `MdJustify`: `Start`, `Center`, `End`, `Between`, `Around`, `Evenly`");
    sb.AppendLine();
}

static Dictionary<string, string> ParseSourceConstants(string text)
{
    var map = new Dictionary<string, string>(StringComparer.Ordinal);

    // Raw string literals: const string Foo = """ ... """;
    var rawRegex = new Regex(
        @"const\s+string\s+(?<name>\w+)\s*=\s*""""""\r?\n(?<body>[\s\S]*?)\r?\n(?<indent>[ \t]*)"""""";",
        RegexOptions.Multiline);
    foreach (Match m in rawRegex.Matches(text))
    {
        var name = m.Groups["name"].Value;
        var indent = m.Groups["indent"].Value;
        var dedented = Dedent(m.Groups["body"].Value, indent);
        map[name] = dedented;
    }

    // Single-line string literals: const string Foo = "...";
    var singleRegex = new Regex(
        @"const\s+string\s+(?<name>\w+)\s*=\s*""(?<body>(?:\\.|[^""\\])*)""\s*;");
    foreach (Match m in singleRegex.Matches(text))
    {
        var name = m.Groups["name"].Value;
        if (!map.ContainsKey(name))
            map[name] = UnescapeCSharpString(m.Groups["body"].Value);
    }

    return map;
}

static List<(string Title, string Code)> ParseExamples(string text, Dictionary<string, string> sources)
{
    var list = new List<(string, string)>();
    var exRegex = new Regex(
        @"<Example\b[^>]*?Title=""(?<title>[^""]+)""[^>]*?Source=""@(?<src>\w+)""",
        RegexOptions.Singleline);
    var exRegexAlt = new Regex(
        @"<Example\b[^>]*?Source=""@(?<src>\w+)""[^>]*?Title=""(?<title>[^""]+)""",
        RegexOptions.Singleline);

    var matches = exRegex.Matches(text).Cast<Match>()
        .Concat(exRegexAlt.Matches(text).Cast<Match>())
        .OrderBy(m => m.Index)
        .ToList();

    var seen = new HashSet<int>();
    foreach (var m in matches)
    {
        if (!seen.Add(m.Index)) continue;
        var title = m.Groups["title"].Value;
        var srcName = m.Groups["src"].Value;
        if (sources.TryGetValue(srcName, out var code))
            list.Add((title, code));
    }

    return list;
}

static List<(string Title, List<ApiRow> Rows)> ParseApiTables(string text)
{
    // Map array field names to their parsed ApiRow list
    var arrays = new Dictionary<string, List<ApiRow>>(StringComparer.Ordinal);
    var arrayRegex = new Regex(
        @"ApiTable\.ApiRow\[\]\s+(?<name>\w+)\s*=\s*\[(?<body>[\s\S]*?)\];",
        RegexOptions.Multiline);
    var rowRegex = new Regex(
        @"new\s*(?:ApiTable\.ApiRow)?\s*\(\s*""(?<p>(?:\\.|[^""\\])*)""\s*,\s*""(?<t>(?:\\.|[^""\\])*)""\s*,\s*""(?<d>(?:\\.|[^""\\])*)""\s*,\s*""(?<desc>(?:\\.|[^""\\])*)""\s*\)",
        RegexOptions.Singleline);

    foreach (Match am in arrayRegex.Matches(text))
    {
        var rows = new List<ApiRow>();
        foreach (Match rm in rowRegex.Matches(am.Groups["body"].Value))
        {
            rows.Add(new ApiRow(
                UnescapeCSharpString(rm.Groups["p"].Value),
                UnescapeCSharpString(rm.Groups["t"].Value),
                UnescapeCSharpString(rm.Groups["d"].Value),
                UnescapeCSharpString(rm.Groups["desc"].Value)));
        }
        arrays[am.Groups["name"].Value] = rows;
    }

    // Match <ApiTable ... Rows="@Props" /> tags in document order (handling '>' inside quoted values like "MdDataTable<TItem> Props")
    var result = new List<(string, List<ApiRow>)>();
    var tagRegex = new Regex(@"<ApiTable\b(?<attrs>(?:""[^""]*""|[^>])*?)/>", RegexOptions.Singleline);
    var titleAttr = new Regex(@"Title=""(?<v>[^""]+)""");
    var rowsAttr = new Regex(@"Rows=""@(?<v>\w+)""");

    foreach (Match tm in tagRegex.Matches(text))
    {
        var attrs = tm.Groups["attrs"].Value;
        var rm = rowsAttr.Match(attrs);
        if (!rm.Success) continue;
        var fieldName = rm.Groups["v"].Value;
        if (!arrays.TryGetValue(fieldName, out var rows) || rows.Count == 0) continue;
        var titleM = titleAttr.Match(attrs);
        var title = titleM.Success ? titleM.Groups["v"].Value : "Props";
        result.Add((title, rows));
    }

    return result;
}

static string BuildGuide(int componentCount, string baseUrl)
{
    return $"""
        # MaterialExpressive — Guide for Agents

        MaterialExpressive is a pure **Material Design 3 Expressive** component library ({componentCount} components) and `NetWasm.UI.Kit` source registry for **NetWasm.UI** (`NwUi` 0.24.0), compiled from C# to WebAssembly with Tailwind CSS v4 and zero component JavaScript.

        ## Setup & Installing Components

        ```bash
        dotnet nwui registry add m3e {baseUrl}/r
        dotnet nwui add @m3e/mdtheme @m3e/mdbutton
        ```

        With `dotnet nwui mcp` running in an app that has `@m3e` registered:
        - Use `llms.txt` to discover component names (built-in `search` only lists `@nwui/*`).
        - Call `view` with `"name": "@m3e/<component>"` to inspect live parameters and source.
        - Call `add` with `"names": ["@m3e/<component>"]` to copy editable source into the app.

        ## Styling Rules (Material Design 3 Expressive)

        - **Tokens only:** Style exclusively with `--m3-*` CSS custom properties (`bg-m3-surface`, `bg-m3-surface-container-low`, `text-m3-on-surface`, `bg-m3-primary-container`, `border-m3-outline-variant`, etc.) from `src/Styles/m3.css` and Tailwind CSS v4 utilities.
        - **RTL parity:** Always use CSS logical properties (`ms-`, `me-`, `ps-`, `pe-`, `start-`, `end-`, `rounded-s-`, `rounded-e-`, `text-start`, `text-end`). Pair any horizontal `translate-x-*` with an `rtl:` counterpart.
        - **Spring corner morphing:** On pill controls that morph corners on press/select, use exact half-height radii (e.g. `rounded-[20px]` for `h-10`, `rounded-[28px]` for `h-14`), never `rounded-full` (`9999px`), so CSS transitions interpolate smoothly.
        - **Dynamic color:** `MdTheme.GenerateCss(...)` generates all 26 M3 2025 Expressive OKLCH color roles in pure C# from any hex seed, scheme (`tonal-spot`, `expressive`, `vibrant`, `fidelity`, `content`, `neutral`, `monochrome`, `fruit-salad`, `rainbow`), contrast (`standard`, `medium`, `high`), and light/dark mode.

        ## `.nwui` Syntax & Common Pitfalls

        - **Named slots:** Always use `<template slot="Name">...</template>`. Never write `<slot:Name>` (it renders as a literal HTML element).
        - **Reactive state:** Use `Signal<T>` for mutable state and `@prop` for reactive component inputs.
        - **Single root in branches:** `@if` / `@else` branches must return a single root element (wrap bare slots in `<span class="contents">@render(Slot)</span>`).
        - **Loops inside conditionals:** `@foreach` cannot be the sole child of an `@if` block (`NWUI002`); wrap in `<div class="contents">` or iterate directly inside an element.
        - **Overlays & accessibility:** Prefer `NwUi.Primitives` (`Dialog`, `AlertDialog`, `Menu`, `Select`, `Popover`, `Tooltip`, `Accordion`, `Disclosure`, `Command`) instead of custom JS portals.

        ## Further Reading

        - [MaterialExpressive Index]({baseUrl}/llms.txt)
        - [Complete Single-File Reference]({baseUrl}/llms-full.txt)
        - [NetWasm.UI Framework Docs](https://matengo.github.io/NetWasm.UI/llms.txt)
        """;
}

static string BuildLlmsIndex(
    Dictionary<string, ComponentManifest> manifests,
    List<(string Category, List<(string RegistryName, string DisplayTitle)> Items)> groups,
    string baseUrl)
{
    var sb = new StringBuilder();
    sb.AppendLine("# MaterialExpressive");
    sb.AppendLine();
    sb.AppendLine("> Pure Material Design 3 Expressive component library & NetWasm.UI.Kit source registry for NetWasm.UI (`NwUi` 0.24.0), styled with OKLCH `--m3-*` CSS tokens and Tailwind CSS v4.");
    sb.AppendLine();
    sb.AppendLine("Read the guide first. In an app with `@m3e` registered, `dotnet nwui view @m3e/<name>`, `dotnet nwui add @m3e/<name>`, and the MCP server `dotnet nwui mcp` work directly with these components.");
    sb.AppendLine();
    sb.AppendLine("## Guide & Reference");
    sb.AppendLine();
    sb.AppendLine($"- [Guide for Agents]({baseUrl}/guide.md): Setup, `--m3-*` styling rules, RTL logical properties, `.nwui` syntax, pitfalls, and `dotnet nwui mcp` usage.");
    sb.AppendLine($"- [Complete Reference (llms-full.txt)]({baseUrl}/llms-full.txt): Single concatenated Markdown file containing the guide, API tables, and `.nwui` examples for all {manifests.Count} components.");
    sb.AppendLine("- [NetWasm.UI Framework (llms.txt)](https://matengo.github.io/NetWasm.UI/llms.txt): Upstream documentation for the underlying NetWasm.UI reactive framework.");
    if (manifests.TryGetValue("mdtheme", out var theme))
        sb.AppendLine($"- [Dynamic Theme & Tokens]({baseUrl}/llms/mdtheme.md): {theme.Description}");
    sb.AppendLine();

    var listed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "mdtheme" };
    foreach (var (category, items) in groups)
    {
        sb.AppendLine($"## {category}");
        sb.AppendLine();
        foreach (var (regName, displayTitle) in items)
        {
            if (!manifests.TryGetValue(regName, out var m)) continue;
            listed.Add(regName);
            sb.AppendLine($"- [{m.Title} ({displayTitle})]({baseUrl}/llms/{m.Name}.md): {m.Description}");
        }
        sb.AppendLine();
    }

    var unlisted = manifests.Values.Where(m => !listed.Contains(m.Name)).OrderBy(m => m.Name).ToList();
    if (unlisted.Count > 0)
    {
        sb.AppendLine("## Other Components");
        sb.AppendLine();
        foreach (var m in unlisted)
            sb.AppendLine($"- [{m.Title}]({baseUrl}/llms/{m.Name}.md): {m.Description}");
        sb.AppendLine();
    }

    sb.AppendLine("## Optional");
    sb.AppendLine();
    sb.AppendLine($"- [Live Interactive Showcase]({baseUrl}/): Interactive WebAssembly docs with live dynamic theme, contrast, RTL, and motion controls.");
    sb.AppendLine($"- [CLI Registry Manifest]({baseUrl}/r/index.json): Machine-readable `NetWasm.UI.Kit` registry index.");
    sb.AppendLine("- [GitHub Repository](https://github.com/Systemad/material-expressive): Full source code, unit tests, and Playwright accessibility tests.");

    return sb.ToString();
}

static string BuildLlmsFull(
    Dictionary<string, ComponentManifest> manifests,
    List<(string Category, List<(string RegistryName, string DisplayTitle)> Items)> groups,
    Dictionary<string, string> componentDocs,
    string guideMd,
    string baseUrl)
{
    var sb = new StringBuilder();
    sb.AppendLine(guideMd.TrimEnd());
    sb.AppendLine();

    var emitted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    if (componentDocs.TryGetValue("mdtheme", out var themeDoc))
    {
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine(themeDoc.TrimEnd());
        sb.AppendLine();
        emitted.Add("mdtheme");
    }

    foreach (var (_, items) in groups)
    {
        foreach (var (regName, _) in items)
        {
            if (!componentDocs.TryGetValue(regName, out var doc)) continue;
            emitted.Add(regName);
            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine(doc.TrimEnd());
            sb.AppendLine();
        }
    }

    foreach (var (name, doc) in componentDocs.OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase))
    {
        if (!emitted.Add(name)) continue;
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine(doc.TrimEnd());
        sb.AppendLine();
    }

    return sb.ToString();
}

static string Dedent(string body, string indent)
{
    var lines = body.Replace("\r\n", "\n").Split('\n');
    for (var i = 0; i < lines.Length; i++)
    {
        if (lines[i].StartsWith(indent, StringComparison.Ordinal))
            lines[i] = lines[i][indent.Length..];
    }
    return string.Join("\n", lines).TrimEnd();
}

static string UnescapeCSharpString(string s) =>
    s.Replace("\\\"", "\"").Replace("\\\\", "\\").Replace("\\n", "\n").Replace("\\t", "\t");

static string EscapeMd(string s) => s.Replace("|", "\\|").Replace("\n", " ");

sealed record ComponentManifest(
    string Name,
    string Title,
    string Description,
    string[] Files,
    string[] NugetDependencies,
    string[] RegistryDependencies);

sealed record ApiRow(string Prop, string Type, string Default, string Description);
