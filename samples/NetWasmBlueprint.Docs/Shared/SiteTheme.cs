using NetWasm.UI.Reactive;

namespace NetWasmBlueprint.Docs.Shared;

/// <summary>Global reactive Material Design 3 Expressive dynamic theme state.</summary>
public static class SiteTheme
{
    public static Signal<bool> Dark { get; } = new(false);
    public static Signal<string> SeedHex { get; } = new("#6750A4");
    public static Signal<int> SeedHue { get; } = new(295);
    public static Signal<int> SeedChroma { get; } = new(140);
    public static Signal<string> Variant { get; } = new("expressive");
    public static Signal<string> Contrast { get; } = new("standard");
    public static Signal<string> Motion { get; } = new("expressive");

    public static void SetSeed(string hex, int hue, int chroma)
    {
        SeedHex.Value = hex;
        SeedHue.Value = hue;
        SeedChroma.Value = chroma;
    }

    public static void SetHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return;
        if (MdTheme.TryHexToHueChroma(hex, out var h, out var c))
        {
            SeedHex.Value = hex!;
            SeedHue.Value = h;
            SeedChroma.Value = c;
        }
    }

    /// <summary>Generates all 26 M3 CSS variables, active motion spring curves, and Kit-bridge variables.</summary>
    public static string Style() =>
        MdTheme.ToStyle(SeedHue.Value, SeedChroma.Value, Dark.Value, Variant.Value, Contrast.Value) +
        MdTheme.MotionStyle(Motion.Value) +
        "--background:var(--m3-surface);--foreground:var(--m3-on-surface);--card:var(--m3-surface-container-low);--card-foreground:var(--m3-on-surface);--popover:var(--m3-surface-container-high);--popover-foreground:var(--m3-on-surface);--primary:var(--m3-primary);--primary-foreground:var(--m3-on-primary);--secondary:var(--m3-secondary-container);--secondary-foreground:var(--m3-on-secondary-container);--muted:var(--m3-surface-container-highest);--muted-foreground:var(--m3-on-surface-variant);--accent:var(--m3-secondary-container);--accent-foreground:var(--m3-on-secondary-container);--border:var(--m3-outline-variant);--input:var(--m3-outline);--ring:var(--m3-primary);";
}
