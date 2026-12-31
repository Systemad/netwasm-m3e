using System;
using System.Globalization;
using NetWasm.UI.Reactive;

namespace MaterialExpressive.Docs.Shared;

/// <summary>Global reactive Material Design 3 Expressive dynamic theme state with <c>localStorage</c> persistence.</summary>
public static class SiteTheme
{
    public static Signal<bool> Dark { get; } = new(false);
    public static Signal<string> SeedHex { get; } = new("#6750A4");
    public static Signal<int> SeedHue { get; } = new(295);
    public static Signal<int> SeedChroma { get; } = new(140);
    public static Signal<string> Variant { get; } = new("tonal-spot");
    public static Signal<string> Contrast { get; } = new("standard");
    public static Signal<string> Motion { get; } = new("expressive");

    private static bool hydrated;

    /// <summary>Restores saved theme settings from <c>localStorage</c> (or system dark-mode preference) once on boot.</summary>
    public static void Hydrate()
    {
        if (hydrated) return;
        hydrated = true;

        try
        {
            var raw = SiteJs.LoadTheme();
            if (string.IsNullOrWhiteSpace(raw))
            {
                Dark.Value = SiteJs.PrefersDark();
                return;
            }

            var parts = raw.Split('|');
            if (parts.Length >= 7)
            {
                Dark.Value = parts[0] == "1";
                if (!string.IsNullOrWhiteSpace(parts[1])) SeedHex.Value = parts[1];
                if (int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var hue))
                    SeedHue.Value = Math.Clamp(hue, 0, 360);
                if (int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var chroma))
                    SeedChroma.Value = Math.Clamp(chroma, 0, 180);
                if (!string.IsNullOrWhiteSpace(parts[4])) Variant.Value = parts[4];
                if (!string.IsNullOrWhiteSpace(parts[5])) Contrast.Value = parts[5];
                if (!string.IsNullOrWhiteSpace(parts[6])) Motion.Value = parts[6];
            }
        }
        catch
        {
            // Ignore in headless/non-browser environments.
        }
    }

    /// <summary>Serializes the current theme signals into a compact pipe-delimited string for <c>localStorage</c>.</summary>
    public static string Serialize() =>
        string.Concat(
            Dark.Value ? "1" : "0", "|",
            SeedHex.Value, "|",
            SeedHue.Value.ToString(CultureInfo.InvariantCulture), "|",
            SeedChroma.Value.ToString(CultureInfo.InvariantCulture), "|",
            Variant.Value, "|",
            Contrast.Value, "|",
            Motion.Value);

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
