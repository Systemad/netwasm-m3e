using System;
using System.Text;
using NetWasm.UI.Reactive;
using NetWasm.UI.Routing;

namespace NetWasmBlueprint.Docs.Shared;

/// <summary>One official NetWasm.UI.Kit ready-made theme preset.</summary>
public sealed record ThemePreset(string Title, string Description, KitTheme Theme);

/// <summary>Global reactive theme state for the Docs Showcase, compatible with <c>dotnet nwui apply</c>.</summary>
public static class SiteTheme
{
    public const string Default = "neutral";
    public const string Own = "own";

    public static KitTheme Neutral { get; } = new();

    public static ThemePreset[] Presets { get; } =
    [
        new("Candy", "Bright pink, round and roomy.", KitTheme.ParsePreset(
            "candy", "h350c22-r20-raised-roomy-rounded",
            light: [("--muted", "oklch(0.97 0.014 350)"), ("--secondary", "oklch(0.97 0.014 350)"), ("--accent", "oklch(0.955 0.026 350)")])),
        new("Citrus", "Lime on neutral grey, crisp and flat.", KitTheme.ParsePreset(
            "citrus", "h125c17-r8-flat-geometric")),
        new("Forest", "Pine green on warm grey, with tight corners.", KitTheme.ParsePreset(
            "forest", "stone-h155c11-r6")),
        new("Graphite", "Black on white, compact and without shadows, for dense tools.", KitTheme.ParsePreset(
            "graphite", "zinc-r4-flat-compact")),
        new("Lavender", "Soft violet with generous corners.", KitTheme.ParsePreset(
            "lavender", "zinc-h300c15-r16",
            light: [("--muted", "oklch(0.968 0.012 300)"), ("--secondary", "oklch(0.968 0.012 300)"), ("--accent", "oklch(0.955 0.02 300)")],
            dark: [("--background", "oklch(0.17 0.02 300)"), ("--card", "oklch(0.22 0.026 300)"), ("--popover", "oklch(0.22 0.026 300)"), ("--muted", "oklch(0.28 0.03 300)"), ("--secondary", "oklch(0.28 0.03 300)"), ("--accent", "oklch(0.3 0.04 300)")])),
        new("Midnight", "Made for dark mode: ice blue on navy.", KitTheme.ParsePreset(
            "midnight", "slate-h255c16-r10-geometric",
            dark: [("--background", "oklch(0.165 0.045 265)"), ("--card", "oklch(0.21 0.052 265)"), ("--popover", "oklch(0.21 0.052 265)"), ("--muted", "oklch(0.275 0.056 265)"), ("--secondary", "oklch(0.275 0.056 265)"), ("--accent", "oklch(0.3 0.065 265)"), ("--muted-foreground", "oklch(0.735 0.045 260)")])),
        new("Mocha", "Coffee and cream.", KitTheme.ParsePreset(
            "mocha", "stone-h50c7-r12-raised",
            light: [("--background", "oklch(0.985 0.008 70)"), ("--muted", "oklch(0.955 0.014 65)"), ("--secondary", "oklch(0.955 0.014 65)"), ("--accent", "oklch(0.94 0.02 65)"), ("--foreground", "oklch(0.24 0.03 50)"), ("--card-foreground", "oklch(0.24 0.03 50)"), ("--popover-foreground", "oklch(0.24 0.03 50)"), ("--muted-foreground", "oklch(0.5 0.03 50)")],
            dark: [("--background", "oklch(0.19 0.018 50)"), ("--card", "oklch(0.235 0.022 50)"), ("--popover", "oklch(0.235 0.022 50)"), ("--muted", "oklch(0.29 0.024 50)"), ("--secondary", "oklch(0.29 0.024 50)"), ("--accent", "oklch(0.31 0.03 50)")])),
        new("Newsprint", "Ink on paper, set in a serif.", KitTheme.ParsePreset(
            "newsprint", "stone-r2-flat-serif",
            light: [("--background", "oklch(0.978 0.008 85)"), ("--card", "oklch(0.99 0.005 85)"), ("--popover", "oklch(0.99 0.005 85)"), ("--muted", "oklch(0.95 0.012 85)"), ("--secondary", "oklch(0.95 0.012 85)"), ("--accent", "oklch(0.94 0.016 85)"), ("--border", "oklch(0.86 0.016 85)"), ("--input", "oklch(0.86 0.016 85)"), ("--muted-foreground", "oklch(0.49 0.014 70)"), ("--destructive", "oklch(0.54 0.22 27.325)")])),
        new("Ocean", "Deep blue on cool grey, with soft corners.", KitTheme.ParsePreset(
            "ocean", "slate-h235c14-r12")),
        new("Sand", "Warm beige with a quiet clay accent.", KitTheme.ParsePreset(
            "sand", "stone-h55c9-r8-humanist",
            light: [("--background", "oklch(0.975 0.013 80)"), ("--card", "oklch(0.992 0.006 80)"), ("--popover", "oklch(0.992 0.006 80)"), ("--muted", "oklch(0.945 0.018 80)"), ("--muted-foreground", "oklch(0.5 0.025 70)"), ("--secondary", "oklch(0.945 0.018 80)"), ("--accent", "oklch(0.93 0.024 80)"), ("--border", "oklch(0.89 0.02 80)"), ("--input", "oklch(0.89 0.02 80)"), ("--destructive", "oklch(0.55 0.22 27.325)")],
            dark: [("--background", "oklch(0.18 0.012 70)"), ("--card", "oklch(0.225 0.014 70)"), ("--popover", "oklch(0.225 0.014 70)")])),
        new("Sunset", "Burnt orange, round and raised.", KitTheme.ParsePreset(
            "sunset", "stone-h40c17-r14-raised-rounded",
            light: [("--background", "oklch(0.99 0.008 60)"), ("--muted", "oklch(0.965 0.016 60)"), ("--secondary", "oklch(0.965 0.016 60)"), ("--accent", "oklch(0.955 0.024 60)")])),
        new("Terminal", "Green phosphor, square corners and a code font.", KitTheme.ParsePreset(
            "terminal", "h145c17-r0-flat-code",
            dark: [("--background", "oklch(0.13 0.01 145)"), ("--foreground", "oklch(0.9 0.09 145)"), ("--card", "oklch(0.17 0.014 145)"), ("--card-foreground", "oklch(0.9 0.09 145)"), ("--popover", "oklch(0.17 0.014 145)"), ("--popover-foreground", "oklch(0.9 0.09 145)"), ("--muted-foreground", "oklch(0.72 0.07 145)")])),
    ];

    public static Signal<bool> Dark { get; } = new(false);

    public static Signal<KitTheme> Current { get; } = new(Neutral);

    public static Signal<string?> Picked { get; } = new(Default);

    private static KitTheme? own;

    public static void Use(KitTheme theme)
    {
        Current.Value = theme;
        var choice = ChoiceOf(theme);
        Picked.Value = choice;
        if (choice == Own)
        {
            own = theme;
        }
    }

    public static void Pick(string choice)
    {
        if (choice == Own)
        {
            Use(own ?? Current.Peek());
            Router.Current?.Navigate("/themes");
        }
        else
        {
            Use(Find(choice));
        }
    }

    public static KitTheme Find(string? code)
    {
        if (string.IsNullOrWhiteSpace(code) || code == Default)
        {
            return Neutral;
        }

        foreach (var preset in Presets)
        {
            if (string.Equals(preset.Theme.Code, code, StringComparison.OrdinalIgnoreCase))
            {
                return preset.Theme;
            }
        }

        return KitTheme.Parse(code) ?? Neutral;
    }

    private static string ChoiceOf(KitTheme theme) => theme.Name ?? (theme.Code == Default ? Default : Own);

    public static string? Style() => Current.Value.Code == Default ? null : Style(Current.Value);

    public static string Style(KitTheme theme)
    {
        var style = new StringBuilder();
        foreach (var (name, value) in theme.Shape())
        {
            style.Append(name).Append(':').Append(value).Append(';');
        }

        foreach (var (name, value) in theme.Colors(Dark.Value))
        {
            style.Append(name).Append(':').Append(value).Append(';');
        }

        return style.ToString();
    }

    public static string Color(KitTheme theme, string variable)
    {
        foreach (var (name, value) in theme.Colors(Dark.Value))
        {
            if (name == variable)
            {
                return value;
            }
        }

        return "";
    }
}
