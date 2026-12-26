using System;
using System.Collections.Generic;
using System.Text;

namespace NetWasmBlueprint.Docs.Shared;

/// <summary>
/// NetWasm.UI.Kit-compatible OKLCH theme generator: base grey, accent colour, radius, shadows, density and font.
/// Matches the variable set of <c>styles/kit.css</c> and <c>dotnet nwui apply &lt;code&gt;</c>.
/// </summary>
public sealed class KitTheme
{
    private const int LightPrimary = 470;
    private const int DarkPrimary = 740;
    private const int DefaultRadius = 10;
    private const int MaxRadius = 32;
    private const int MaxChroma = 25;
    private const int DefaultChartHue = 260;
    private const int DefaultChartChroma = 180;

    private static readonly int[] ChartHues = [0, 280, 140, 50, 100];
    private static readonly int[] ChartLight = [540, 640, 600, 450, 580];
    private static readonly int[] ChartDark = [660, 780, 740, 600, 700];
    private static readonly int[] ChartChroma = [100, 65, 90, 100, 100];

    private static readonly Grey[] Greys =
    [
        new("neutral", 0, 0, 0, 0),
        new("zinc", 286, 6, 16, 2),
        new("slate", 257, 35, 42, 7),
        new("stone", 60, 7, 13, 2),
    ];

    private static readonly AccentColor[] NamedAccents =
    [
        new("mono", 0, -1),
        new("blue", 260, 21),
        new("violet", 293, 24),
        new("green", 150, 15),
        new("orange", 45, 17),
        new("rose", 15, 21),
    ];

    private static readonly Option[] ShadowOptions =
    [
        new("soft"),
        new("flat",
            ("--elevation-xs", "0 0 #0000"),
            ("--elevation-sm", "0 0 #0000"),
            ("--elevation-md", "0 0 #0000"),
            ("--elevation-lg", "0 0 #0000")),
        new("raised",
            ("--elevation-xs", "0 1px 3px 0 rgb(0 0 0 / 0.1), 0 1px 2px -1px rgb(0 0 0 / 0.1)"),
            ("--elevation-sm", "0 4px 6px -1px rgb(0 0 0 / 0.1), 0 2px 4px -2px rgb(0 0 0 / 0.1)"),
            ("--elevation-md", "0 10px 15px -3px rgb(0 0 0 / 0.1), 0 4px 6px -4px rgb(0 0 0 / 0.1)"),
            ("--elevation-lg", "0 20px 25px -5px rgb(0 0 0 / 0.15), 0 8px 10px -6px rgb(0 0 0 / 0.15)")),
    ];

    private static readonly Option[] DensityOptions =
    [
        new("regular"),
        new("compact", ("--spacing", "0.225rem")),
        new("roomy", ("--spacing", "0.275rem")),
    ];

    private static readonly Option[] FontOptions =
    [
        new("sans"),
        new("humanist", ("--font-sans", "Seravek, \"Gill Sans Nova\", Ubuntu, Calibri, \"DejaVu Sans\", sans-serif")),
        new("geometric", ("--font-sans", "Avenir, Montserrat, Corbel, \"URW Gothic\", sans-serif")),
        new("rounded", ("--font-sans", "ui-rounded, \"Hiragino Maru Gothic ProN\", Quicksand, Comfortaa, \"Arial Rounded MT Bold\", Calibri, sans-serif")),
        new("serif", ("--font-sans", "ui-serif, Georgia, Cambria, \"Times New Roman\", Times, serif")),
        new("code", ("--font-sans", "ui-monospace, SFMono-Regular, Menlo, Consolas, \"Liberation Mono\", monospace")),
    ];

    public static string[] Bases { get; } = Names(Greys);
    public static string[] Accents { get; } = Names(NamedAccents);
    public static string[] Shadows { get; } = Names(ShadowOptions);
    public static string[] Densities { get; } = Names(DensityOptions);
    public static string[] Fonts { get; } = Names(FontOptions);
    public static string[] Radii { get; } = ["0", "4", "8", "10", "16", "24"];

    public string Base { get; init; } = "neutral";
    public string Accent { get; init; } = "mono";
    public int Radius { get; init; } = DefaultRadius;
    public string Shadow { get; init; } = "soft";
    public string Density { get; init; } = "regular";
    public string Font { get; init; } = "sans";
    public string? Name { get; init; }
    public (string Name, string Value)[] Light { get; init; } = [];
    public (string Name, string Value)[] Dark { get; init; } = [];

    public string Code
    {
        get
        {
            if (Name is not null)
            {
                return Name;
            }

            var code = new StringBuilder();
            Append(Base, "neutral");
            Append(Accent, "mono");
            Append("r" + Radius.ToString(), "r" + DefaultRadius.ToString());
            Append(Shadow, "soft");
            Append(Density, "regular");
            Append(Font, "sans");
            return code.Length == 0 ? "neutral" : code.ToString();

            void Append(string word, string unless)
            {
                if (word != unless)
                {
                    code.Append(code.Length == 0 ? "" : "-").Append(word);
                }
            }
        }
    }

    public static KitTheme ParsePreset(
        string name,
        string code,
        (string Name, string Value)[]? light = null,
        (string Name, string Value)[]? dark = null)
    {
        var parsed = Parse(code) ?? new KitTheme();
        return new KitTheme
        {
            Name = name,
            Base = parsed.Base,
            Accent = parsed.Accent,
            Radius = parsed.Radius,
            Shadow = parsed.Shadow,
            Density = parsed.Density,
            Font = parsed.Font,
            Light = light ?? [],
            Dark = dark ?? [],
        };
    }

    public static KitTheme? Parse(string code)
    {
        string? grey = null, accent = null, shadow = null, density = null, font = null;
        int? radius = null;
        foreach (var word in code.ToLowerInvariant().Split('-'))
        {
            if (Array.IndexOf(Bases, word) >= 0) { grey = word; continue; }
            if (Array.IndexOf(Accents, word) >= 0) { accent = word; continue; }
            if (Array.IndexOf(Shadows, word) >= 0) { shadow = word; continue; }
            if (Array.IndexOf(Densities, word) >= 0) { density = word; continue; }
            if (Array.IndexOf(Fonts, word) >= 0) { font = word; continue; }
            if (word.Length > 1 && word[0] == 'r' && Number(word, 1, word.Length) is { } r and <= MaxRadius)
            {
                radius = r;
                continue;
            }

            if (CustomAccent(word) is not null)
            {
                accent = word;
                continue;
            }

            return null;
        }

        return new KitTheme
        {
            Base = grey ?? "neutral",
            Accent = accent ?? "mono",
            Radius = radius ?? DefaultRadius,
            Shadow = shadow ?? "soft",
            Density = density ?? "regular",
            Font = font ?? "sans",
        };
    }

    public List<(string Name, string Value)> Colors(bool dark)
    {
        var grey = Array.Find(Greys, g => g.Name == Base)!;
        var accent = Array.Find(NamedAccents, a => a.Name == Accent) ?? CustomAccent(Accent)!;
        string Tone(int lightness) => Oklch(lightness, lightness < 300 ? grey.Dark : lightness < 800 ? grey.Middle : lightness < 985 ? grey.Light : 0, grey.Hue);
        string Primary(int lightness, int percent) => Oklch(lightness, accent.Chroma * 10 * percent / 100, accent.Hue);

        var background = dark ? Tone(145) : Tone(1000);
        var raised = dark ? Tone(205) : Tone(1000);
        var foreground = dark ? Tone(985) : Tone(145);
        var quiet = dark ? Tone(269) : Tone(970);
        var onQuiet = dark ? Tone(985) : Tone(205);
        var mono = accent.Chroma < 0;
        var primary = mono ? Tone(dark ? 922 : 205) : dark ? Primary(DarkPrimary, 75) : Primary(LightPrimary, 100);
        var onPrimary = dark ? Tone(205) : Tone(985);

        List<(string Name, string Value)> colors =
        [
            ("--background", background),
            ("--foreground", foreground),
            ("--card", raised),
            ("--card-foreground", foreground),
            ("--popover", raised),
            ("--popover-foreground", foreground),
            ("--primary", primary),
            ("--primary-foreground", onPrimary),
            ("--secondary", quiet),
            ("--secondary-foreground", onQuiet),
            ("--muted", quiet),
            ("--muted-foreground", Tone(dark ? 708 : 540)),
            ("--accent", quiet),
            ("--accent-foreground", onQuiet),
            ("--destructive", dark ? "oklch(0.704 0.191 22.216)" : "oklch(0.577 0.245 27.325)"),
            ("--border", dark ? "oklch(1 0 0 / 10%)" : Tone(922)),
            ("--input", dark ? "oklch(1 0 0 / 15%)" : Tone(922)),
            ("--ring", mono ? Tone(dark ? 556 : 708) : primary),
        ];

        for (var i = 0; i < ChartHues.Length; i++)
        {
            var chroma = mono ? DefaultChartChroma : Math.Clamp(accent.Chroma * 10, 40, 200);
            colors.Add(("--chart-" + (i + 1).ToString(), Oklch(
                (dark ? ChartDark : ChartLight)[i],
                chroma * ChartChroma[i] / 100,
                ((mono ? DefaultChartHue : accent.Hue) + ChartHues[i]) % 360)));
        }

        foreach (var (name, value) in dark ? Dark : Light)
        {
            var index = colors.FindIndex(c => c.Name == name);
            if (index >= 0)
            {
                colors[index] = (name, value);
            }
        }

        return colors;
    }

    public List<(string Name, string Value)> Shape()
    {
        var result = new List<(string, string)>();
        if (Radius != DefaultRadius)
        {
            result.Add(("--radius", Fraction(Radius * 625, 4) + "rem"));
        }

        result.AddRange(Array.Find(ShadowOptions, o => o.Name == Shadow)!.Variables);
        result.AddRange(Array.Find(DensityOptions, o => o.Name == Density)!.Variables);
        result.AddRange(Array.Find(FontOptions, o => o.Name == Font)!.Variables);
        return result;
    }

    private static AccentColor? CustomAccent(string word)
    {
        var c = word.IndexOf('c');
        return c > 0 && word[0] == 'h'
            && Number(word, 1, c) is { } hue and < 360 && Number(word, c + 1, word.Length) is { } chroma and <= MaxChroma
                ? new(word, hue, chroma)
                : null;
    }

    private static int? Number(string text, int start, int end)
    {
        if (end <= start || end - start > 3 || (text[start] == '0' && end - start > 1))
        {
            return null;
        }

        var result = 0;
        for (var i = start; i < end; i++)
        {
            if (text[i] is < '0' or > '9')
            {
                return null;
            }

            result = (result * 10) + text[i] - '0';
        }

        return result;
    }

    private static string Oklch(int lightness, int chroma, int hue) =>
        "oklch(" + Fraction(lightness, 3) + " " + Fraction(chroma, 3) + " " + (chroma == 0 ? 0 : hue).ToString() + ")";

    private static string Fraction(int value, int digits)
    {
        var text = value.ToString().PadLeft(digits + 1, '0');
        var fraction = text[^digits..].TrimEnd('0');
        return text[..^digits] + (fraction.Length == 0 ? "" : "." + fraction);
    }

    private static string[] Names(Named[] options)
    {
        var names = new string[options.Length];
        for (var i = 0; i < names.Length; i++)
        {
            names[i] = options[i].Name;
        }

        return names;
    }

    private class Named(string name)
    {
        public string Name => name;
    }

    private sealed class Grey(string name, int hue, int dark, int middle, int light) : Named(name)
    {
        public int Hue => hue;
        public int Dark => dark;
        public int Middle => middle;
        public int Light => light;
    }

    private sealed class AccentColor(string name, int hue, int chroma) : Named(name)
    {
        public int Hue => hue;
        public int Chroma => chroma;
    }

    private sealed class Option(string name, params (string Name, string Value)[] variables) : Named(name)
    {
        public (string Name, string Value)[] Variables => variables;
    }
}
