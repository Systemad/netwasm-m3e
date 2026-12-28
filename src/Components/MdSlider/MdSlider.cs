using System;
using System.Collections.Generic;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasm.M3E;

/// <summary>
/// Material Design 3 Expressive range slider featuring 5 track sizes (xs–xl), discrete tick marks,
/// centered midpoint fill, horizontal &amp; vertical orientations, end stop dot, and zero-lag native
/// <c>&lt;input type="range"&gt;</c>.
/// </summary>
public sealed class MdSlider : Component
{
    /// <summary>Supported <see cref="Size"/> values for <see cref="MdSlider"/>.</summary>
    public static class Sizes
    {
        public const string Xs = "xs";
        public const string Sm = "sm";
        public const string Md = "md";
        public const string Lg = "lg";
        public const string Xl = "xl";
    }

    /// <summary>Supported <see cref="Orientation"/> values for <see cref="MdSlider"/>.</summary>
    public static class Orientations
    {
        public const string Horizontal = "horizontal";
        public const string Vertical = "vertical";
    }

    /// <summary>Controlled value signal.</summary>
    public Signal<double>? Value { get; set; }
    /// <summary>Initial value when uncontrolled.</summary>
    public double DefaultValue { get; set; } = 50;
    /// <summary>Callback invoked on input/change.</summary>
    public Action<double>? OnValueChange { get; set; }
    /// <summary>Minimum bound.</summary>
    public Prop<double> Min { get; set; } = 0;
    /// <summary>Maximum bound.</summary>
    public Prop<double> Max { get; set; } = 100;
    /// <summary>Step increment.</summary>
    public Prop<double> Step { get; set; } = 1;
    /// <summary>Track size preset: <c>xs</c>, <c>sm</c>, <c>md</c>, <c>lg</c>, or <c>xl</c>.</summary>
    public Prop<string> Size { get; set; } = "sm";
    /// <summary>Orientation: <c>horizontal</c> or <c>vertical</c>.</summary>
    public Prop<string> Orientation { get; set; } = "horizontal";
    /// <summary>Displays tick dots along the track at each step when <c>true</c>.</summary>
    public Prop<bool> Discrete { get; set; } = false;
    /// <summary>Grows the active fill outward from the midpoint (50%) instead of the start when <c>true</c>.</summary>
    public Prop<bool> Centered { get; set; } = false;
    /// <summary>Disables interaction when <c>true</c>.</summary>
    public Prop<bool> Disabled { get; set; } = false;
    /// <summary>Shows the numeric readout beside the track.</summary>
    public Prop<bool> ShowValue { get; set; } = false;
    /// <summary>Accessible label for the native range input.</summary>
    public Prop<string?> AriaLabel { get; set; }

    /// <summary>Normalizes size to <c>xs</c>, <c>sm</c>, <c>md</c>, <c>lg</c>, or <c>xl</c>.</summary>
    public static string NormalizeSize(string? s) => s switch
    {
        "xs" or "sm" or "md" or "lg" or "xl" => s,
        _ => "sm",
    };

    /// <summary>Normalizes orientation to <c>horizontal</c> or <c>vertical</c>.</summary>
    public static string NormalizeOrientation(string? o) =>
        o == "vertical" ? "vertical" : "horizontal";

    /// <summary>Computes clamped percentage (0..100).</summary>
    public static int ComputePercent(double value, double min = 0, double max = 100)
    {
        if (max <= min) return 0;
        var clamped = Math.Clamp(value, min, max);
        return (int)Math.Round(((clamped - min) / (max - min)) * 100.0, MidpointRounding.AwayFromZero);
    }

    /// <summary>Computes tick percentages for discrete sliders (capped at 25 ticks).</summary>
    public static int[] ComputeTicks(double min, double max, double step)
    {
        if (max <= min || step <= 0) return Array.Empty<int>();
        var count = (int)Math.Round((max - min) / step);
        if (count < 2 || count > 24) return Array.Empty<int>();
        var list = new List<int>(count + 1);
        for (var i = 0; i <= count; i++)
        {
            list.Add((int)Math.Round((i * 100.0) / count, MidpointRounding.AwayFromZero));
        }
        return list.ToArray();
    }

    /// <inheritdoc />
    protected override Node Build()
    {
        var active = Value ?? new Signal<double>(DefaultValue);
        int Pct() => ComputePercent(active.Value, Min.Value, Max.Value);
        double PctD()
        {
            var min = Min.Value;
            var max = Max.Value;
            if (max <= min) return 0;
            return ((Math.Clamp(active.Value, min, max) - min) / (max - min)) * 100.0;
        }
        bool IsVertical() => NormalizeOrientation(Orientation.Value) == "vertical";

        void Apply(DomEvent e)
        {
            if (Disabled.Value || !TryParseDouble(e.Value, out var parsed)) return;
            var next = Math.Clamp(parsed, Min.Value, Max.Value);
            if (next == active.Peek()) return;
            active.Value = next;
            OnValueChange?.Invoke(next);
        }

        string TrackThicknessH() => NormalizeSize(Size.Value) switch
        {
            "xs" => "h-2",
            "md" => "h-6",
            "lg" => "h-10",
            "xl" => "h-14",
            _ => "h-4",
        };

        string TrackThicknessV() => NormalizeSize(Size.Value) switch
        {
            "xs" => "w-2",
            "md" => "w-6",
            "lg" => "w-10",
            "xl" => "w-14",
            _ => "w-4",
        };

        string ControlHeightH() => NormalizeSize(Size.Value) switch
        {
            "xs" => "h-8",
            "lg" => "h-14",
            "xl" => "h-16",
            _ => "h-11",
        };

        string ControlWidthV() => NormalizeSize(Size.Value) switch
        {
            "xs" => "w-8",
            "lg" => "w-14",
            "xl" => "w-16",
            _ => "w-11",
        };

        string ActiveStyleH()
        {
            var pct = PctD();
            if (Centered.Value)
            {
                if (pct >= 50)
                {
                    return "inset-inline-start:50%;width:max(0px,calc(" + FmtNum(pct - 50) + "% - 8px))";
                }
                return "inset-inline-start:calc(" + FmtNum(pct) + "% + 8px);width:max(0px,calc(" + FmtNum(50 - pct) + "% - 8px))";
            }
            return "inset-inline-start:0;width:max(0px,calc(" + FmtNum(pct) + "% - 8px))";
        }

        string ActiveRadiusH() => Centered.Value
            ? "rounded-m3-xs"
            : "rounded-s-m3-full rounded-e-m3-xs";

        string InactiveStyleH() => Centered.Value
            ? "inset-inline-start:0;inset-inline-end:0"
            : "inset-inline-start:min(100%,calc(" + FmtNum(PctD()) + "% + 8px));inset-inline-end:0";

        string InactiveRadiusH() => Centered.Value
            ? "rounded-m3-full"
            : "rounded-s-m3-xs rounded-e-m3-full";

        bool IsTickActive(int tickPct)
        {
            var pct = Pct();
            if (Centered.Value)
            {
                var lo = Math.Min(50, pct);
                var hi = Math.Max(50, pct);
                return tickPct >= lo && tickPct <= hi;
            }
            return tickPct <= pct;
        }

        Node BuildHorizontal() => Div(
            Attr("data-slot", "md-slider-control"),
            Attr("class", () => "relative flex w-full grow items-center group-data-[disabled=true]/md-sl:pointer-events-none group-data-[disabled=true]/md-sl:opacity-38 " + ControlHeightH()),
            Div(
                Attr("aria-hidden", "true"),
                Attr("class", () => "pointer-events-none relative w-full " + ControlHeightH()),
                Div(
                    Attr("data-slot", "md-slider-inactive"),
                    Attr("class", () => "absolute inset-y-0 my-auto bg-m3-secondary-container " + TrackThicknessH() + " " + InactiveRadiusH()),
                    Style(InactiveStyleH),
                    When(
                        () => !Centered.Value && !Discrete.Value,
                        () => Span(Class("absolute end-1.5 top-1/2 size-1 -translate-y-1/2 rounded-m3-full bg-m3-primary")))),
                Div(
                    Attr("data-slot", "md-slider-active"),
                    Attr("class", () => "absolute inset-y-0 my-auto bg-m3-primary " + TrackThicknessH() + " " + ActiveRadiusH()),
                    Style(ActiveStyleH)),
                When(
                    () => Discrete.Value,
                    () => Div(
                        Attr("data-slot", "md-slider-ticks"),
                        Class("pointer-events-none absolute inset-0"),
                        new For<int, int>(
                            () => ComputeTicks(Min.Value, Max.Value, Step.Value),
                            t => t,
                            t => Span(
                                Attr("data-slot", "md-slider-tick"),
                                Attr("class", () =>
                                {
                                    var nearHandle = Math.Abs(t - Pct()) < 3;
                                    if (nearHandle) return "hidden";
                                    return "absolute top-1/2 size-1 -translate-x-1/2 -translate-y-1/2 rounded-m3-full rtl:translate-x-1/2 "
                                        + (IsTickActive(t) ? "bg-m3-on-primary/75" : "bg-m3-primary/75");
                                }),
                                Style(() => "inset-inline-start:" + (t == 0 ? "6px" : (t == 100 ? "calc(100% - 6px)" : t.ToString() + "%"))))) )),
                Div(
                    Attr("data-slot", "md-slider-handle"),
                    Attr("class", () => "absolute top-1/2 w-1 -translate-y-1/2 rounded-m3-full bg-m3-primary transition-[width,box-shadow] duration-150 ease-m3-fast-effects motion-reduce:transition-none group-active/md-sl:w-0.5 group-has-[:focus-visible]/md-sl:ring-4 group-has-[:focus-visible]/md-sl:ring-m3-primary/35 " + ControlHeightH()),
                    Style(() => "inset-inline-start:calc(" + FmtNum(PctD()) + "% - 2px)"))),
            Input(
                Type("range"),
                Attr("data-slot", "md-slider-input"),
                Attr("min", () => FmtNum(Min.Value)),
                Attr("max", () => FmtNum(Max.Value)),
                Attr("step", () => Step.Value <= 0 ? "any" : FmtNum(Step.Value)),
                Attr("aria-label", () => string.IsNullOrWhiteSpace(AriaLabel.Value) ? "Slider" : AriaLabel.Value),
                Attr("disabled", () => Disabled.Value ? "" : null),
                Html.Value(() => FmtNum(Math.Clamp(active.Value, Min.Value, Max.Value))),
                OnInput(Apply),
                OnChange(Apply),
                Class("absolute inset-0 m-0 h-full w-full cursor-pointer appearance-none opacity-0 disabled:pointer-events-none disabled:cursor-not-allowed [&::-webkit-slider-thumb]:h-11 [&::-webkit-slider-thumb]:w-1 [&::-webkit-slider-thumb]:appearance-none [&::-moz-range-thumb]:h-11 [&::-moz-range-thumb]:w-1")));

        Node BuildVertical() => Div(
            Attr("data-slot", "md-slider-control"),
            Attr("class", () => "relative flex h-52 items-center justify-center group-data-[disabled=true]/md-sl:pointer-events-none group-data-[disabled=true]/md-sl:opacity-38 " + ControlWidthV()),
            Div(
                Attr("aria-hidden", "true"),
                Attr("class", () => "pointer-events-none relative h-full " + ControlWidthV()),
                Div(
                    Attr("data-slot", "md-slider-inactive"),
                    Attr("class", () => "absolute inset-x-0 mx-auto rounded-t-m3-full rounded-b-m3-xs bg-m3-secondary-container " + TrackThicknessV()),
                    Style(() => "top:0;bottom:min(100%,calc(" + FmtNum(PctD()) + "% + 8px))"),
                    Span(Class("absolute inset-x-0 top-1.5 mx-auto size-1 rounded-m3-full bg-m3-primary"))),
                Div(
                    Attr("data-slot", "md-slider-active"),
                    Attr("class", () => "absolute inset-x-0 bottom-0 mx-auto rounded-b-m3-full rounded-t-m3-xs bg-m3-primary " + TrackThicknessV()),
                    Style(() => "height:max(0px,calc(" + FmtNum(PctD()) + "% - 8px))")),
                Div(
                    Attr("data-slot", "md-slider-handle"),
                    Attr("class", () => "absolute inset-x-0 mx-auto h-1 rounded-m3-full bg-m3-primary transition-[height,box-shadow] duration-150 ease-m3-fast-effects motion-reduce:transition-none group-active/md-sl:h-0.5 group-has-[:focus-visible]/md-sl:ring-4 group-has-[:focus-visible]/md-sl:ring-m3-primary/35 " + ControlWidthV()),
                    Style(() => "bottom:calc(" + FmtNum(PctD()) + "% - 2px)"))),
            Input(
                Type("range"),
                Attr("data-slot", "md-slider-input"),
                Attr("aria-orientation", "vertical"),
                Attr("min", () => FmtNum(Min.Value)),
                Attr("max", () => FmtNum(Max.Value)),
                Attr("step", () => Step.Value <= 0 ? "any" : FmtNum(Step.Value)),
                Attr("aria-label", () => string.IsNullOrWhiteSpace(AriaLabel.Value) ? "Slider" : AriaLabel.Value),
                Attr("disabled", () => Disabled.Value ? "" : null),
                Html.Value(() => FmtNum(Math.Clamp(active.Value, Min.Value, Max.Value))),
                OnInput(Apply),
                OnChange(Apply),
                Style("writing-mode:vertical-lr;direction:rtl"),
                Class("absolute inset-0 m-0 h-full w-full cursor-pointer appearance-none opacity-0 disabled:pointer-events-none disabled:cursor-not-allowed")));

        return Div(
            Attr("data-slot", "md-slider"),
            Attr("data-size", () => NormalizeSize(Size.Value)),
            Attr("data-orientation", () => NormalizeOrientation(Orientation.Value)),
            Attr("data-discrete", () => Discrete.Value ? "true" : "false"),
            Attr("data-centered", () => Centered.Value ? "true" : "false"),
            Attr("data-disabled", () => Disabled.Value ? "true" : null),
            Splat([
                Attr("class", () => IsVertical()
                    ? "group/md-sl relative inline-flex flex-col items-center gap-2 select-none"
                    : "group/md-sl relative flex w-full items-center gap-3 select-none"),
                .. Attributes
            ]),
            new Show(IsVertical, BuildVertical, BuildHorizontal),
            When(
                () => ShowValue.Value,
                () => Span(
                    Attr("data-slot", "md-slider-value"),
                    Class("w-11 shrink-0 text-center text-sm font-medium text-m3-on-surface-variant tabular-nums"),
                    Text(() =>
                    {
                        var v = Math.Clamp(active.Value, Min.Value, Max.Value);
                        return Step.Value >= 1.0
                            ? ((int)Math.Round(v)).ToString(System.Globalization.CultureInfo.InvariantCulture)
                            : FmtNum(v);
                    }))));
    }

    private static string FmtNum(double v) =>
        v.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);

    private static bool TryParseDouble(string? text, out double result)
    {
        result = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var s = text!.Trim();
        var neg = false;
        var i = 0;
        if (s[0] == '-') { neg = true; i = 1; }
        else if (s[0] == '+') { i = 1; }
        double val = 0;
        var digits = false;
        while (i < s.Length && s[i] >= '0' && s[i] <= '9') { digits = true; val = val * 10 + (s[i] - '0'); i++; }
        if (i < s.Length && s[i] == '.')
        {
            i++;
            var f = 0.1;
            while (i < s.Length && s[i] >= '0' && s[i] <= '9') { digits = true; val += (s[i] - '0') * f; f *= 0.1; i++; }
        }
        if (!digits || i != s.Length) return false;
        result = neg ? -val : val;
        return true;
    }
}
