using System;
using System.Text;

namespace MaterialExpressive;

/// <summary>
/// Pure C# Material Design 3 Expressive dynamic color engine using OKLCH.
/// Supports all 9 official M3 scheme variants (<c>tonal-spot</c>, <c>expressive</c>, <c>vibrant</c>,
/// <c>neutral</c>, <c>monochrome</c>, <c>fidelity</c>, <c>content</c>, <c>rainbow</c>, <c>fruit-salad</c>),
/// all 3 contrast levels (<c>standard</c>, <c>medium</c>, <c>high</c>), arbitrary seed colors, and light/dark modes.
/// </summary>
public sealed class MdTheme
{
    /// <summary>All 9 official Material Design 3 dynamic scheme variants with human-readable labels.</summary>
    public static readonly (string Id, string Label)[] VariantChoices =
    [
        (MdSchemeVariant.TonalSpot, "Tonal Spot"),
        (MdSchemeVariant.Vibrant, "Vibrant"),
        (MdSchemeVariant.Fidelity, "Fidelity"),
        (MdSchemeVariant.Expressive, "Expressive"),
        (MdSchemeVariant.Monochrome, "Monochrome"),
        (MdSchemeVariant.Neutral, "Neutral"),
        (MdSchemeVariant.Content, "Content"),
        (MdSchemeVariant.Rainbow, "Rainbow"),
        (MdSchemeVariant.FruitSalad, "Fruit Salad"),
    ];

    /// <summary>Generates inline CSS variables for the selected Material Design 3 motion scheme (<c>expressive</c> or <c>standard</c>).</summary>
    public static string MotionStyle(string? motion = "expressive") =>
        motion == MdMotion.Standard
            ? "--m3-ease-fast-spatial:cubic-bezier(0.27, 1.06, 0.18, 1.00);--m3-ease-default-spatial:cubic-bezier(0.27, 1.06, 0.18, 1.00);--m3-ease-slow-spatial:cubic-bezier(0.27, 1.06, 0.18, 1.00);"
            : "--m3-ease-fast-spatial:cubic-bezier(0.42, 1.67, 0.21, 0.90);--m3-ease-default-spatial:cubic-bezier(0.38, 1.21, 0.22, 1.00);--m3-ease-slow-spatial:cubic-bezier(0.39, 1.29, 0.35, 0.98);";

    /// <summary>All 9 official Material Design 3 dynamic scheme variants.</summary>
    public static readonly string[] Variants =
    [
        "tonal-spot",
        "expressive",
        "vibrant",
        "neutral",
        "monochrome",
        "fidelity",
        "content",
        "rainbow",
        "fruit-salad",
    ];

    /// <summary>All 3 official Material Design 3 contrast levels.</summary>
    public static readonly string[] Contrasts =
    [
        "standard",
        "medium",
        "high",
    ];

    /// <summary>Both official Material Design 3 motion schemes.</summary>
    public static readonly string[] MotionSchemes =
    [
        "expressive",
        "standard",
    ];

    /// <summary>Curated seed color presets (Name, Hex, OKLCH Hue, Chroma thousandths).</summary>
    public static readonly (string Name, string Hex, int Hue, int Chroma)[] Seeds =
    [
        ("Baseline Purple", "#6750A4", 295, 140),
        ("Ocean Blue", "#1A65D6", 255, 155),
        ("Forest Green", "#2E7D32", 148, 125),
        ("Terracotta", "#C85A17", 45, 145),
        ("Rose Pink", "#D81B60", 355, 165),
        ("Teal", "#00796B", 185, 115),
    ];

    /// <summary>Normalizes a scheme variant name to one of the 9 official M3 variants.</summary>
    public static string NormalizeVariant(string? variant) => variant switch
    {
        "expressive" => "expressive",
        "vibrant" => "vibrant",
        "neutral" => "neutral",
        "monochrome" => "monochrome",
        "fidelity" => "fidelity",
        "content" => "content",
        "rainbow" => "rainbow",
        "fruit-salad" => "fruit-salad",
        _ => "tonal-spot",
    };

    /// <summary>Normalizes a contrast level to <c>standard</c>, <c>medium</c>, or <c>high</c>.</summary>
    public static string NormalizeContrast(string? contrast) => contrast switch
    {
        "medium" => "medium",
        "high" => "high",
        _ => "standard",
    };

    /// <summary>Converts a <c>#RRGGBB</c> hex color into an approximate OKLCH hue (0..359) and chroma (0..220 thousandths) without globalization dependencies.</summary>
    public static bool TryHexToHueChroma(string? hex, out int hue, out int chroma)
    {
        hue = 295;
        chroma = 140;
        if (string.IsNullOrWhiteSpace(hex)) return false;
        var s = hex.Trim();
        if (s.StartsWith("#", StringComparison.Ordinal)) s = s[1..];
        if (s.Length != 6) return false;
        if (!TryHexByte(s, 0, out var r) || !TryHexByte(s, 2, out var g) || !TryHexByte(s, 4, out var b)) return false;

        // Linear sRGB -> OKLab -> OKLCH
        var lr = SrgbToLinear(r / 255.0);
        var lg = SrgbToLinear(g / 255.0);
        var lb = SrgbToLinear(b / 255.0);

        var l = Math.Cbrt(0.4122214708 * lr + 0.5363325363 * lg + 0.0514459929 * lb);
        var m = Math.Cbrt(0.2119034982 * lr + 0.6806995451 * lg + 0.1073969566 * lb);
        var sv = Math.Cbrt(0.0883024619 * lr + 0.2817188376 * lg + 0.6299787005 * lb);

        var a = 1.9779984951 * l - 2.4285922050 * m + 0.4505937099 * sv;
        var bv = 0.0259040371 * l + 0.7827717662 * m - 0.8086757660 * sv;

        var c = Math.Sqrt(a * a + bv * bv);
        var hRad = Math.Atan2(bv, a);
        var hDeg = (int)Math.Round(hRad * (180.0 / Math.PI));
        if (hDeg < 0) hDeg += 360;

        hue = hDeg % 360;
        chroma = Math.Clamp((int)Math.Round(c * 1000.0), 0, 220);
        return true;
    }

    /// <summary>Generates an inline CSS variable string setting all 26 M3 color roles for the given seed, scheme variant, contrast level, and light/dark mode.</summary>
    public static string ToStyle(int hue, int chroma = 140, bool dark = false, string? variant = "tonal-spot", string? contrast = "standard")
    {
        var v = NormalizeVariant(variant);
        var ct = NormalizeContrast(contrast);
        var h = ((hue % 360) + 360) % 360;
        var baseC = Math.Clamp(chroma, 0, 220);

        // Derive the 5 M3 key color palettes (hue + chroma) per official M3 Dynamic Color 2025 spec
        int pHue = h, sHue = h;
        int tHue = RotateHue(h, [0, 20, 71, 161, 333, 360], [-40, 48, -32, 40, -32]);
        int nHue = h;
        int pC = baseC, sC = baseC / 3, tC = (baseC * 2) / 3, nC = 10, nvC = 18;

        switch (v)
        {
            case "expressive":
                // Official M3 Expressive 2025 spec: primary stays on source hue; secondary/tertiary use piecewise hue rotations
                pHue = h;
                sHue = RotateHue(h, [0, 105, 140, 204, 253, 278, 300, 333, 360], [-160, 155, -100, 96, -96, -156, -165, -160]);
                tHue = RotateHue(h, [0, 105, 140, 204, 253, 278, 300, 333, 360], [-165, 160, -105, 101, -101, -160, -170, -165]);
                nHue = RotateHue(h, [0, 71, 124, 253, 278, 300, 360], [10, 0, 10, 0, 10, 0]);
                pC = Math.Max(baseC, dark ? 120 : 145);
                sC = Math.Max(baseC * 45 / 100, dark ? 55 : 72);
                tC = Math.Max(baseC * 80 / 100, 115);
                nC = dark ? 14 : 18;
                nvC = dark ? 22 : 26;
                break;

            case "vibrant":
                pHue = h;
                sHue = RotateHue(h, [0, 38, 105, 140, 333, 360], [-14, 10, -14, 10, -14]);
                tHue = RotateHue(h, [0, 38, 71, 105, 140, 161, 253, 333, 360], [-72, 35, 24, -24, 62, 50, 62, -72]);
                nHue = RotateHue(h, [0, 38, 105, 140, 333, 360], [-14, 10, -14, 10, -14]);
                pC = Math.Min(210, Math.Max(baseC + 35, 175));
                sC = Math.Max(baseC * 65 / 100, 85);
                tC = Math.Max(baseC * 85 / 100, 120);
                nC = 14;
                nvC = 24;
                break;

            case "neutral":
                tHue = RotateHue(h, [0, 38, 105, 161, 204, 278, 333, 360], [-32, 26, 10, -39, 24, -15, -32]);
                pC = Math.Min(baseC, 55);
                sC = Math.Min(baseC / 3, 35);
                tC = Math.Min(baseC / 2, 55);
                nC = 6;
                nvC = 10;
                break;

            case "monochrome":
                pC = 0; sC = 0; tC = 0; nC = 0; nvC = 0;
                break;

            case "fidelity":
                pHue = h;
                sHue = h;
                tHue = (h + 30) % 360;
                pC = baseC;
                sC = baseC * 55 / 100;
                tC = baseC * 75 / 100;
                nC = Math.Min(20, baseC / 8);
                nvC = Math.Min(32, baseC / 5);
                break;

            case "content":
                pHue = h;
                sHue = h;
                tHue = (h + 300) % 360;
                pC = baseC;
                sC = baseC * 45 / 100;
                tC = baseC * 65 / 100;
                nC = Math.Min(16, baseC / 9);
                nvC = Math.Min(26, baseC / 6);
                break;

            case "rainbow":
                pHue = h;
                sHue = h;
                tHue = (h + 60) % 360;
                pC = Math.Max(baseC, 145);
                sC = Math.Max(baseC / 2, 65);
                tC = Math.Max(baseC * 75 / 100, 100);
                nC = 0;
                nvC = 0;
                break;

            case "fruit-salad":
                pHue = (h + 310) % 360;
                sHue = (h + 310) % 360;
                tHue = h;
                nHue = h;
                pC = Math.Max(baseC, 155);
                sC = Math.Max(baseC * 65 / 100, 95);
                tC = Math.Max(baseC * 85 / 100, 125);
                nC = 16;
                nvC = 24;
                break;
        }

        // Contrast adjustments: push lightness separation farther for medium (3:1+) and high (7:1+)
        var boost = ct == "high" ? 2 : (ct == "medium" ? 1 : 0);

        var sb = new StringBuilder(1100);
        void Var(string name, int l, int ch, int hu) =>
            sb.Append(name).Append(":oklch(")
              .Append(Frac3(Math.Clamp(l, 0, 1000))).Append(' ')
              .Append(Frac3(Math.Clamp(ch, 0, 240))).Append(' ')
              .Append(ch <= 0 ? 0 : hu).Append(");");

        if (!dark)
        {
            var priL = 440 - boost * 70;
            var onPriL = 1000;
            var priContL = 910 - boost * 65;
            var onPriContL = 240 - boost * 70;
            var secContL = 910 - boost * 55;
            var onSecContL = 240 - boost * 70;
            var onSurfL = 227 - boost * 55;
            var onSurfVarL = 398 - boost * 75;
            var outlineL = 567 - boost * 110;
            var outlineVarL = 829 - boost * 120;

            Var("--m3-primary", priL, pC, pHue);
            Var("--m3-on-primary", onPriL, 0, 0);
            Var("--m3-primary-container", priContL, pC * (40 + boost * 15) / 100, pHue);
            Var("--m3-on-primary-container", onPriContL, pC * 65 / 100, pHue);

            Var("--m3-secondary", 490 - boost * 75, sC, sHue);
            Var("--m3-on-secondary", 1000, 0, 0);
            Var("--m3-secondary-container", secContL, sC * (60 + boost * 15) / 100, sHue);
            Var("--m3-on-secondary-container", onSecContL, sC * 75 / 100, sHue);

            Var("--m3-tertiary", 480 - boost * 75, tC, tHue);
            Var("--m3-on-tertiary", 1000, 0, 0);
            Var("--m3-tertiary-container", 900 - boost * 65, tC * (55 + boost * 15) / 100, tHue);
            Var("--m3-on-tertiary-container", 250 - boost * 70, tC * 65 / 100, tHue);

            Var("--m3-error", 490 - boost * 75, 190, 25);
            Var("--m3-on-error", 1000, 0, 0);
            Var("--m3-error-container", 920 - boost * 65, 50 + boost * 25, 25);
            Var("--m3-on-error-container", 280 - boost * 75, 120, 25);

            Var("--m3-surface", 984, nC * 8 / 10, nHue);
            Var("--m3-surface-dim", 890, nC, nHue);
            Var("--m3-surface-bright", 984, nC * 8 / 10, nHue);
            Var("--m3-surface-container-lowest", 1000, 0, 0);
            Var("--m3-surface-container-low", 967, nC * 9 / 10, nHue);
            Var("--m3-surface-container", 954, nC * 11 / 10, nHue);
            Var("--m3-surface-container-high", 933, nC * 12 / 10, nHue);
            Var("--m3-surface-container-highest", 914, nC * 12 / 10, nHue);

            Var("--m3-on-surface", onSurfL, nC, nHue);
            Var("--m3-on-surface-variant", onSurfVarL, nvC, nHue);
            Var("--m3-outline", outlineL, nvC, nHue);
            Var("--m3-outline-variant", outlineVarL, nvC * 8 / 10, nHue);

            if (v == "monochrome")
            {
                Var("--m3-chart-1", 340, 0, nHue);
                Var("--m3-chart-2", 460, 0, nHue);
                Var("--m3-chart-3", 580, 0, nHue);
                Var("--m3-chart-4", 700, 0, nHue);
                Var("--m3-chart-5", 240, 0, nHue);
            }
            else
            {
                var cc = Math.Clamp(Math.Max(pC, 110), 95, 165);
                Var("--m3-chart-1", 490 - boost * 35, cc, pHue);
                Var("--m3-chart-2", 540 - boost * 35, Math.Max(tC, 105), tHue);
                Var("--m3-chart-3", 520 - boost * 35, cc * 82 / 100, (pHue + 120) % 360);
                Var("--m3-chart-4", 560 - boost * 35, cc * 86 / 100, (pHue + 215) % 360);
                Var("--m3-chart-5", 460 - boost * 35, cc * 80 / 100, (pHue + 285) % 360);
            }
            Var("--m3-chart-grid", outlineVarL, nvC * 8 / 10, nHue);
        }
        else
        {
            var priL = 810 + boost * 65;
            var onPriL = 280 - boost * 70;
            var priContL = 380 - boost * 25;
            var onPriContL = 920 + boost * 35;
            var onSurfL = 914 + boost * 40;
            var onSurfVarL = 829 + boost * 60;
            var outlineL = 657 + boost * 90;
            var outlineVarL = 398 + boost * 100;

            Var("--m3-primary", priL, pC * 72 / 100, pHue);
            Var("--m3-on-primary", onPriL, pC * 65 / 100, pHue);
            Var("--m3-primary-container", priContL, pC * 78 / 100, pHue);
            Var("--m3-on-primary-container", onPriContL, pC * 36 / 100, pHue);

            Var("--m3-secondary", 810 + boost * 65, sC * 75 / 100, sHue);
            Var("--m3-on-secondary", 280 - boost * 70, sC * 75 / 100, sHue);
            Var("--m3-secondary-container", 380 - boost * 25, sC * 85 / 100, sHue);
            Var("--m3-on-secondary-container", 920 + boost * 35, sC * 50 / 100, sHue);

            Var("--m3-tertiary", 820 + boost * 65, tC * 80 / 100, tHue);
            Var("--m3-on-tertiary", 300 - boost * 70, tC * 75 / 100, tHue);
            Var("--m3-tertiary-container", 400 - boost * 25, tC * 85 / 100, tHue);
            Var("--m3-on-tertiary-container", 920 + boost * 35, tC * 45 / 100, tHue);

            Var("--m3-error", 800 + boost * 65, 120, 25);
            Var("--m3-on-error", 280 - boost * 70, 120, 25);
            Var("--m3-error-container", 380 - boost * 25, 140, 25);
            Var("--m3-on-error-container", 920 + boost * 35, 40, 25);

            Var("--m3-surface", 187, nC * 12 / 10, nHue);
            Var("--m3-surface-dim", 187, nC * 12 / 10, nHue);
            Var("--m3-surface-bright", 346, nC, nHue);
            Var("--m3-surface-container-lowest", 164, nC * 13 / 10, nHue);
            Var("--m3-surface-container-low", 227, nC, nHue);
            Var("--m3-surface-container", 245, nC * 13 / 10, nHue);
            Var("--m3-surface-container-high", 286, nC * 13 / 10, nHue);
            Var("--m3-surface-container-highest", 330, nC * 12 / 10, nHue);

            Var("--m3-on-surface", onSurfL, nC * 8 / 10, nHue);
            Var("--m3-on-surface-variant", onSurfVarL, nvC * 9 / 10, nHue);
            Var("--m3-outline", outlineL, nvC * 9 / 10, nHue);
            Var("--m3-outline-variant", outlineVarL, nvC * 9 / 10, nHue);

            if (v == "monochrome")
            {
                Var("--m3-chart-1", 860, 0, nHue);
                Var("--m3-chart-2", 740, 0, nHue);
                Var("--m3-chart-3", 620, 0, nHue);
                Var("--m3-chart-4", 500, 0, nHue);
                Var("--m3-chart-5", 930, 0, nHue);
            }
            else
            {
                var cc = Math.Clamp(Math.Max(pC * 75 / 100, 95), 85, 130);
                Var("--m3-chart-1", 780 + boost * 40, cc, pHue);
                Var("--m3-chart-2", 790 + boost * 40, Math.Max(tC * 78 / 100, 90), tHue);
                Var("--m3-chart-3", 770 + boost * 40, cc * 85 / 100, (pHue + 120) % 360);
                Var("--m3-chart-4", 810 + boost * 40, cc * 88 / 100, (pHue + 215) % 360);
                Var("--m3-chart-5", 740 + boost * 40, cc * 82 / 100, (pHue + 285) % 360);
            }
            Var("--m3-chart-grid", outlineVarL, nvC * 9 / 10, nHue);
        }

        return sb.ToString();
    }

    private static double SrgbToLinear(double c) =>
        c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);

    private static int RotateHue(int hue, int[] breakpoints, int[] rotations)
    {
        for (var i = 0; i < breakpoints.Length - 1; i++)
        {
            if (hue >= breakpoints[i] && hue < breakpoints[i + 1])
            {
                return (((hue + rotations[i]) % 360) + 360) % 360;
            }
        }
        return hue;
    }

    private static bool TryHexByte(string s, int offset, out int value)
    {
        value = 0;
        var hi = HexVal(s[offset]);
        var lo = HexVal(s[offset + 1]);
        if (hi < 0 || lo < 0) return false;
        value = (hi << 4) | lo;
        return true;
    }

    private static int HexVal(char ch) => ch switch
    {
        >= '0' and <= '9' => ch - '0',
        >= 'a' and <= 'f' => ch - 'a' + 10,
        >= 'A' and <= 'F' => ch - 'A' + 10,
        _ => -1,
    };

    private static string Frac3(int value)
    {
        if (value <= 0) return "0";
        if (value >= 1000) return "1";
        var d0 = (char)('0' + (value / 100));
        var d1 = (char)('0' + ((value / 10) % 10));
        var d2 = (char)('0' + (value % 10));
        if (d2 != '0') return "0." + d0 + d1 + d2;
        if (d1 != '0') return "0." + d0 + d1;
        return "0." + d0;
    }
}
