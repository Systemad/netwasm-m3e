using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// Material Design 3 Expressive range slider featuring a thick 16dp active/inactive track with a 4dp gap around
/// the vertical pill handle, end stop dot, and zero-lag native <c>&lt;input type="range"&gt;</c>.
/// </summary>
public sealed class MdSlider : Component
{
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
    /// <summary>Disables interaction when <c>true</c>.</summary>
    public Prop<bool> Disabled { get; set; } = false;
    /// <summary>Shows the numeric readout beside the track.</summary>
    public Prop<bool> ShowValue { get; set; } = false;
    /// <summary>Accessible label for the native range input.</summary>
    public Prop<string?> AriaLabel { get; set; }

    /// <summary>Computes clamped percentage (0..100).</summary>
    public static int ComputePercent(double value, double min = 0, double max = 100)
    {
        if (max <= min) return 0;
        var clamped = Math.Clamp(value, min, max);
        return (int)Math.Round(((clamped - min) / (max - min)) * 100.0, MidpointRounding.AwayFromZero);
    }

    /// <inheritdoc />
    protected override Node Build()
    {
        var active = Value ?? new Signal<double>(DefaultValue);
        int Pct() => ComputePercent(active.Value, Min.Value, Max.Value);

        void Apply(DomEvent e)
        {
            if (Disabled.Value || !TryParseDouble(e.Value, out var parsed)) return;
            var next = Math.Clamp(parsed, Min.Value, Max.Value);
            if (next == active.Peek()) return;
            active.Value = next;
            OnValueChange?.Invoke(next);
        }

        return Div(
            Attr("data-slot", "md-slider"),
            Attr("data-disabled", () => Disabled.Value ? "true" : null),
            Splat([Class("group/md-sl relative flex w-full items-center gap-3 select-none"), .. Attributes]),
            Div(
                Attr("data-slot", "md-slider-control"),
                Class("relative flex h-11 w-full grow items-center group-data-[disabled=true]/md-sl:pointer-events-none group-data-[disabled=true]/md-sl:opacity-38"),
                // Track layer: absolute positioning anchored to Pct% so handle aligns pixel-for-pixel with native <input type="range">
                Div(
                    Attr("aria-hidden", "true"),
                    Class("pointer-events-none relative h-11 w-full"),
                    Div(
                        Attr("data-slot", "md-slider-active"),
                        Class("absolute inset-y-0 start-0 my-auto h-4 rounded-s-m3-full rounded-e-m3-xs bg-m3-primary"),
                        Style(() => "width:max(0px,calc(" + Pct().ToString() + "% - 8px))")),
                    Div(
                        Attr("data-slot", "md-slider-inactive"),
                        Class("absolute inset-y-0 end-0 my-auto h-4 rounded-s-m3-xs rounded-e-m3-full bg-m3-secondary-container"),
                        Style(() => "inset-inline-start:min(100%,calc(" + Pct().ToString() + "% + 8px))"),
                        Span(Class("absolute end-1.5 top-1/2 size-1 -translate-y-1/2 rounded-m3-full bg-m3-primary"))),
                    Div(
                        Attr("data-slot", "md-slider-handle"),
                        Class("absolute top-1/2 h-11 w-1 -translate-y-1/2 rounded-m3-full bg-m3-primary transition-[width] duration-150 ease-m3-fast-effects group-active/md-sl:w-0.5"),
                        Style(() => "inset-inline-start:calc(" + Pct().ToString() + "% - 2px)"))),
                Input(
                    Type("range"),
                    Attr("data-slot", "md-slider-input"),
                    Attr("min", () => ((int)Math.Round(Min.Value)).ToString()),
                    Attr("max", () => ((int)Math.Round(Max.Value)).ToString()),
                    Attr("step", () => Step.Value <= 0 ? "1" : ((int)Math.Round(Step.Value)).ToString()),
                    Attr("aria-label", () => string.IsNullOrWhiteSpace(AriaLabel.Value) ? "Slider" : AriaLabel.Value),
                    Attr("disabled", () => Disabled.Value ? "" : null),
                    Html.Value(() => ((int)Math.Round(Math.Clamp(active.Value, Min.Value, Max.Value))).ToString()),
                    OnInput(Apply),
                    OnChange(Apply),
                    Class("absolute inset-0 m-0 h-full w-full cursor-pointer appearance-none opacity-0 disabled:pointer-events-none disabled:cursor-not-allowed [&::-webkit-slider-thumb]:h-11 [&::-webkit-slider-thumb]:w-1 [&::-webkit-slider-thumb]:appearance-none [&::-moz-range-thumb]:h-11 [&::-moz-range-thumb]:w-1"))),
            When(
                () => ShowValue.Value,
                () => Span(
                    Attr("data-slot", "md-slider-value"),
                    Class("min-w-9 shrink-0 text-end text-sm font-medium text-m3-on-surface-variant tabular-nums"),
                    Text(() => ((int)Math.Round(Math.Clamp(active.Value, Min.Value, Max.Value))).ToString()))));
    }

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
