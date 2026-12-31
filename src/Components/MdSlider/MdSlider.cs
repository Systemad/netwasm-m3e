using System;
using System.Collections.Generic;
using System.Globalization;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive slider featuring 5 track sizes (xs–xl), single &amp; two-thumb range selection,
/// discrete tick marks, centered midpoint fill, inset leading/trailing icons, floating value popup labels,
/// optional drag thickness expansion, horizontal &amp; vertical orientations, and zero-lag native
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

    /// <summary>Controlled value signal for single-thumb sliders.</summary>
    public Signal<double>? Value { get; set; }
    /// <summary>Initial value when uncontrolled.</summary>
    public double DefaultValue { get; set; } = 50;
    /// <summary>Callback invoked on single-thumb input/change.</summary>
    public Action<double>? OnValueChange { get; set; }

    /// <summary>Enables two-thumb non-crossing range selection when <c>true</c>.</summary>
    public Prop<bool> Range { get; set; } = false;
    /// <summary>Controlled start value signal when <see cref="Range"/> is <c>true</c>.</summary>
    public Signal<double>? StartValue { get; set; }
    /// <summary>Controlled end value signal when <see cref="Range"/> is <c>true</c>.</summary>
    public Signal<double>? EndValue { get; set; }
    /// <summary>Initial start value when uncontrolled in range mode.</summary>
    public double DefaultStartValue { get; set; } = 25;
    /// <summary>Initial end value when uncontrolled in range mode.</summary>
    public double DefaultEndValue { get; set; } = 75;
    /// <summary>Callback invoked when either range thumb changes: <c>(start, end)</c>.</summary>
    public Action<double, double>? OnRangeChange { get; set; }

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
    /// <summary>Shows a floating M3 value popup pill above each thumb on hover, drag, or focus (including when disabled).</summary>
    public Prop<bool> Labelled { get; set; } = false;
    /// <summary>Optional custom formatter for floating popup labels.</summary>
    public Func<double, string>? FormatLabel { get; set; }
    /// <summary>Smoothly expands track thickness while pressing/dragging when <c>true</c>.</summary>
    public Prop<bool> ExpandOnDrag { get; set; } = false;

    /// <summary>Optional inset icon at the leading end of the track (on active fill).</summary>
    public Slot? LeadingIcon { get; set; }
    /// <summary>Optional alternate inset icon at the leading end when on the inactive track.</summary>
    public Slot? LeadingInactiveIcon { get; set; }
    /// <summary>Optional inset icon at the trailing end of the track (on active fill).</summary>
    public Slot? TrailingIcon { get; set; }
    /// <summary>Optional alternate inset icon at the trailing end when on the inactive track.</summary>
    public Slot? TrailingInactiveIcon { get; set; }

    /// <summary>Accessible label for the native range input.</summary>
    public Prop<string?> AriaLabel { get; set; }
    /// <summary>Accessible label for the start thumb in range mode.</summary>
    public Prop<string?> StartAriaLabel { get; set; }
    /// <summary>Accessible label for the end thumb in range mode.</summary>
    public Prop<string?> EndAriaLabel { get; set; }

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
        var startSig = StartValue ?? new Signal<double>(Math.Min(DefaultStartValue, DefaultEndValue));
        var endSig = EndValue ?? new Signal<double>(Math.Max(DefaultStartValue, DefaultEndValue));

        var pointerDown = new Signal<bool>(false);
        var dragging = new Signal<bool>(false);
        var hovered = new Signal<bool>(false);
        var focused = new Signal<bool>(false);
        var activeThumb = new Signal<string>("");

        double ToPctD(double v)
        {
            var min = Min.Value;
            var max = Max.Value;
            if (max <= min) return 0;
            return ((Math.Clamp(v, min, max) - min) / (max - min)) * 100.0;
        }

        int Pct() => ComputePercent(active.Value, Min.Value, Max.Value);
        double PctD() => ToPctD(active.Value);
        double StartPctD() => ToPctD(Math.Min(startSig.Value, endSig.Value));
        double EndPctD() => ToPctD(Math.Max(startSig.Value, endSig.Value));
        bool IsVertical() => NormalizeOrientation(Orientation.Value) == "vertical" && !Range.Value;
        bool HasInsetIcons() => (LeadingIcon is not null || LeadingInactiveIcon is not null || TrailingIcon is not null || TrailingInactiveIcon is not null)
            && !Centered.Value && !Range.Value;

        string FormatVal(double v)
        {
            var clamped = Math.Clamp(v, Min.Value, Max.Value);
            if (FormatLabel is not null) return FormatLabel(clamped);
            return Step.Value >= 1.0
                ? ((int)Math.Round(clamped)).ToString(CultureInfo.InvariantCulture)
                : FmtNum(clamped);
        }

        void ApplySingle(DomEvent e)
        {
            if (Disabled.Value || !TryParseDouble(e.Value, out var parsed)) return;
            var next = Math.Clamp(parsed, Min.Value, Max.Value);
            if (next == active.Peek()) return;
            active.Value = next;
            OnValueChange?.Invoke(next);
        }

        void ApplyStart(DomEvent e)
        {
            if (Disabled.Value || !TryParseDouble(e.Value, out var parsed)) return;
            var upper = Math.Clamp(endSig.Peek(), Min.Value, Max.Value);
            var next = Math.Clamp(parsed, Min.Value, upper);
            if (next == startSig.Peek()) return;
            startSig.Value = next;
            OnRangeChange?.Invoke(next, upper);
        }

        void ApplyEnd(DomEvent e)
        {
            if (Disabled.Value || !TryParseDouble(e.Value, out var parsed)) return;
            var lower = Math.Clamp(startSig.Peek(), Min.Value, Max.Value);
            var next = Math.Clamp(parsed, lower, Max.Value);
            if (next == endSig.Peek()) return;
            endSig.Value = next;
            OnRangeChange?.Invoke(lower, next);
        }

        bool IsExpanded() => ExpandOnDrag.Value && !Disabled.Value && pointerDown.Value;

        string TrackThicknessH() => (NormalizeSize(Size.Value), IsExpanded()) switch
        {
            ("xs", false) => "h-2",
            ("xs", true) => "h-4",
            ("md", false) => "h-6",
            ("md", true) => "h-9",
            ("lg", false) => "h-10",
            ("lg", true) => "h-12",
            ("xl", false) => "h-14",
            ("xl", true) => "h-16",
            (_, true) => "h-7",
            _ => "h-4",
        };

        string TrackThicknessV() => (NormalizeSize(Size.Value), IsExpanded()) switch
        {
            ("xs", false) => "w-2",
            ("xs", true) => "w-4",
            ("md", false) => "w-6",
            ("md", true) => "w-9",
            ("lg", false) => "w-10",
            ("lg", true) => "w-12",
            ("xl", false) => "w-14",
            ("xl", true) => "w-16",
            (_, true) => "w-7",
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

        string MotionTrackH() => dragging.Value
            ? "transition-[height] duration-150 ease-m3-fast-spatial motion-reduce:transition-none"
            : "transition-[height,inset-inline-start,inset-inline-end,width] duration-200 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none";

        string MotionHandleH() => dragging.Value
            ? "transition-[width,box-shadow] duration-150 ease-m3-fast-effects motion-reduce:transition-none"
            : "transition-[width,box-shadow,inset-inline-start] duration-200 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none";

        string MotionTrackV() => dragging.Value
            ? "transition-[width] duration-150 ease-m3-fast-spatial motion-reduce:transition-none"
            : "transition-[width,top,bottom,height] duration-200 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none";

        string MotionHandleV() => dragging.Value
            ? "transition-[height,box-shadow] duration-150 ease-m3-fast-effects motion-reduce:transition-none"
            : "transition-[height,box-shadow,bottom] duration-200 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none";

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

        // For Centered sliders, split the inactive track into left and right segments with an 8px cutout around the handle
        // so the inactive track never bleeds behind the handle gap.
        string CenteredLeftInactiveStyleH()
        {
            var pct = PctD();
            return pct >= 50
                ? "inset-inline-start:0;width:50%"
                : "inset-inline-start:0;width:max(0px,calc(" + FmtNum(pct) + "% - 8px))";
        }

        string CenteredRightInactiveStyleH()
        {
            var pct = PctD();
            return pct >= 50
                ? "inset-inline-start:min(100%,calc(" + FmtNum(pct) + "% + 8px));inset-inline-end:0"
                : "inset-inline-start:50%;inset-inline-end:0";
        }

        string InactiveStyleH() =>
            "inset-inline-start:min(100%,calc(" + FmtNum(PctD()) + "% + 8px));inset-inline-end:0";

        bool IsTickActive(int tickPct)
        {
            if (Range.Value)
            {
                var lo = ComputePercent(Math.Min(startSig.Value, endSig.Value), Min.Value, Max.Value);
                var hi = ComputePercent(Math.Max(startSig.Value, endSig.Value), Min.Value, Max.Value);
                return tickPct >= lo && tickPct <= hi;
            }
            var pct = Pct();
            if (Centered.Value)
            {
                var lo = Math.Min(50, pct);
                var hi = Math.Max(50, pct);
                return tickPct >= lo && tickPct <= hi;
            }
            return tickPct <= pct;
        }

        bool ShowPopup(string thumb = "") => Labelled.Value &&
            (hovered.Value || focused.Value || (pointerDown.Value && !Disabled.Value)) &&
            (string.IsNullOrEmpty(thumb) || string.IsNullOrEmpty(activeThumb.Value) || activeThumb.Value == thumb || hovered.Value);

        Node BuildPopupH(Func<double> pctFn, Func<string> labelFn, string thumb = "") => Span(
            Attr("data-slot", "md-slider-label"),
            Attr("aria-hidden", "true"),
            Attr("class", () => "pointer-events-none absolute -top-9 z-30 inline-flex min-w-8 -translate-x-1/2 items-center justify-center rounded-m3-full bg-m3-inverse-surface px-2.5 py-1 text-xs font-medium text-m3-inverse-on-surface shadow-m3-1 rtl:translate-x-1/2 origin-bottom "
                + (dragging.Value
                    ? "transition-[opacity,transform] duration-150 ease-m3-fast-spatial motion-reduce:transition-none "
                    : "transition-[opacity,transform,inset-inline-start] duration-200 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none ")
                + (ShowPopup(thumb) ? "opacity-100 scale-100" : "opacity-0 scale-75")),
            Style(() => "inset-inline-start:" + FmtNum(pctFn()) + "%"),
            Text(labelFn));

        Node BuildPopupV() => Span(
            Attr("data-slot", "md-slider-label"),
            Attr("aria-hidden", "true"),
            Attr("class", () => "pointer-events-none absolute start-full ms-2 z-30 inline-flex min-w-8 translate-y-1/2 items-center justify-center rounded-m3-full bg-m3-inverse-surface px-2.5 py-1 text-xs font-medium text-m3-inverse-on-surface shadow-m3-1 origin-left rtl:origin-right "
                + (dragging.Value
                    ? "transition-[opacity,transform] duration-150 ease-m3-fast-spatial motion-reduce:transition-none "
                    : "transition-[opacity,transform,bottom] duration-200 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none ")
                + (ShowPopup() ? "opacity-100 scale-100" : "opacity-0 scale-75")),
            Style(() => "bottom:" + FmtNum(PctD()) + "%"),
            Text(() => FormatVal(active.Value)));

        Node BuildRangeHorizontal() => Div(
            Attr("data-slot", "md-slider-control"),
            Attr("class", () => "relative flex w-full grow items-center " + ControlHeightH()),
            Div(
                Attr("aria-hidden", "true"),
                Attr("class", () => "pointer-events-none relative w-full group-data-[disabled=true]/md-sl:opacity-38 " + ControlHeightH()),
                // Left inactive track
                Div(
                    Attr("data-slot", "md-slider-inactive-start"),
                    Attr("class", () => "absolute inset-y-0 my-auto rounded-s-m3-full rounded-e-m3-xs bg-m3-secondary-container " + TrackThicknessH() + " " + MotionTrackH()),
                    Style(() => "inset-inline-start:0;width:max(0px,calc(" + FmtNum(StartPctD()) + "% - 8px))"),
                    When(
                        () => !Discrete.Value && StartPctD() > 5,
                        () => Span(Class("absolute start-1.5 top-1/2 size-1 -translate-y-1/2 rounded-m3-full bg-m3-primary")))),
                // Right inactive track
                Div(
                    Attr("data-slot", "md-slider-inactive"),
                    Attr("class", () => "absolute inset-y-0 my-auto rounded-s-m3-xs rounded-e-m3-full bg-m3-secondary-container " + TrackThicknessH() + " " + MotionTrackH()),
                    Style(() => "inset-inline-start:min(100%,calc(" + FmtNum(EndPctD()) + "% + 8px));inset-inline-end:0"),
                    When(
                        () => !Discrete.Value && EndPctD() < 95,
                        () => Span(Class("absolute end-1.5 top-1/2 size-1 -translate-y-1/2 rounded-m3-full bg-m3-primary")))),
                // Active track between start and end
                Div(
                    Attr("data-slot", "md-slider-active"),
                    Attr("class", () => "absolute inset-y-0 my-auto rounded-m3-xs bg-m3-primary " + TrackThicknessH() + " " + MotionTrackH()),
                    Style(() => "inset-inline-start:calc(" + FmtNum(StartPctD()) + "% + 8px);width:max(0px,calc(" + FmtNum(Math.Max(0, EndPctD() - StartPctD())) + "% - 16px))")),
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
                                    var nearStart = Math.Abs(t - StartPctD()) < 3;
                                    var nearEnd = Math.Abs(t - EndPctD()) < 3;
                                    if (nearStart || nearEnd) return "hidden";
                                    return "absolute top-1/2 size-1 -translate-x-1/2 -translate-y-1/2 rounded-m3-full rtl:translate-x-1/2 "
                                        + (IsTickActive(t) ? "bg-m3-on-primary/75" : "bg-m3-primary/75");
                                }),
                                Style(() => "inset-inline-start:" + (t == 0 ? "6px" : (t == 100 ? "calc(100% - 6px)" : t.ToString() + "%"))))))),
                // Start handle
                Div(
                    Attr("data-slot", "md-slider-handle-start"),
                    Attr("class", () => "absolute top-1/2 w-1 -translate-y-1/2 rounded-m3-full bg-m3-primary " + MotionHandleH()
                        + (activeThumb.Value == "start" && pointerDown.Value && !Disabled.Value ? " !w-0.5" : "")
                        + " " + ControlHeightH()),
                    Style(() => "inset-inline-start:calc(" + FmtNum(StartPctD()) + "% - 2px)")),
                // End handle
                Div(
                    Attr("data-slot", "md-slider-handle-end"),
                    Attr("class", () => "absolute top-1/2 w-1 -translate-y-1/2 rounded-m3-full bg-m3-primary " + MotionHandleH()
                        + (activeThumb.Value == "end" && pointerDown.Value && !Disabled.Value ? " !w-0.5" : "")
                        + " " + ControlHeightH()),
                    Style(() => "inset-inline-start:calc(" + FmtNum(EndPctD()) + "% - 2px)"))),
            When(() => Labelled.Value, () => BuildPopupH(StartPctD, () => FormatVal(Math.Min(startSig.Value, endSig.Value)), "start")),
            When(() => Labelled.Value, () => BuildPopupH(EndPctD, () => FormatVal(Math.Max(startSig.Value, endSig.Value)), "end")),
            // Start thumb input
            Input(
                Type("range"),
                Attr("data-slot", "md-slider-input-start"),
                Attr("min", () => FmtNum(Min.Value)),
                Attr("max", () => FmtNum(Max.Value)),
                Attr("step", () => Step.Value <= 0 ? "any" : FmtNum(Step.Value)),
                Attr("aria-label", () => string.IsNullOrWhiteSpace(StartAriaLabel.Value) ? "Range start" : StartAriaLabel.Value),
                Attr("disabled", () => Disabled.Value ? "" : null),
                Html.Value(() => FmtNum(Math.Clamp(startSig.Value, Min.Value, Max.Value))),
                OnInput(ApplyStart),
                OnChange(ApplyStart),
                On("pointerdown", _ => { if (!Disabled.Value) { activeThumb.Value = "start"; pointerDown.Value = true; dragging.Value = false; } }),
                On("pointermove", _ => { if (pointerDown.Value) dragging.Value = true; }),
                On("pointerup", _ => { pointerDown.Value = false; dragging.Value = false; activeThumb.Value = ""; }),
                On("pointercancel", _ => { pointerDown.Value = false; dragging.Value = false; activeThumb.Value = ""; }),
                On("focus", _ => { focused.Value = true; activeThumb.Value = "start"; }),
                On("blur", _ => { focused.Value = false; activeThumb.Value = ""; }),
                Attr("class", () => "pointer-events-none absolute inset-0 m-0 h-full w-full appearance-none bg-transparent opacity-0 disabled:pointer-events-none [&::-webkit-slider-thumb]:pointer-events-auto [&::-webkit-slider-thumb]:h-11 [&::-webkit-slider-thumb]:w-6 [&::-webkit-slider-thumb]:cursor-pointer [&::-webkit-slider-thumb]:appearance-none [&::-moz-range-thumb]:pointer-events-auto [&::-moz-range-thumb]:h-11 [&::-moz-range-thumb]:w-6 [&::-moz-range-thumb]:cursor-pointer "
                    + (StartPctD() > 90 ? "z-20" : "z-10"))),
            // End thumb input
            Input(
                Type("range"),
                Attr("data-slot", "md-slider-input-end"),
                Attr("min", () => FmtNum(Min.Value)),
                Attr("max", () => FmtNum(Max.Value)),
                Attr("step", () => Step.Value <= 0 ? "any" : FmtNum(Step.Value)),
                Attr("aria-label", () => string.IsNullOrWhiteSpace(EndAriaLabel.Value) ? "Range end" : EndAriaLabel.Value),
                Attr("disabled", () => Disabled.Value ? "" : null),
                Html.Value(() => FmtNum(Math.Clamp(endSig.Value, Min.Value, Max.Value))),
                OnInput(ApplyEnd),
                OnChange(ApplyEnd),
                On("pointerdown", _ => { if (!Disabled.Value) { activeThumb.Value = "end"; pointerDown.Value = true; dragging.Value = false; } }),
                On("pointermove", _ => { if (pointerDown.Value) dragging.Value = true; }),
                On("pointerup", _ => { pointerDown.Value = false; dragging.Value = false; activeThumb.Value = ""; }),
                On("pointercancel", _ => { pointerDown.Value = false; dragging.Value = false; activeThumb.Value = ""; }),
                On("focus", _ => { focused.Value = true; activeThumb.Value = "end"; }),
                On("blur", _ => { focused.Value = false; activeThumb.Value = ""; }),
                Attr("class", () => "pointer-events-none absolute inset-0 m-0 h-full w-full appearance-none bg-transparent opacity-0 disabled:pointer-events-none [&::-webkit-slider-thumb]:pointer-events-auto [&::-webkit-slider-thumb]:h-11 [&::-webkit-slider-thumb]:w-6 [&::-webkit-slider-thumb]:cursor-pointer [&::-webkit-slider-thumb]:appearance-none [&::-moz-range-thumb]:pointer-events-auto [&::-moz-range-thumb]:h-11 [&::-moz-range-thumb]:w-6 [&::-moz-range-thumb]:cursor-pointer "
                    + (StartPctD() > 90 ? "z-10" : "z-20"))));

        Node BuildHorizontal() => Div(
            Attr("data-slot", "md-slider-control"),
            Attr("class", () => "relative flex w-full grow items-center " + ControlHeightH()),
            Div(
                Attr("aria-hidden", "true"),
                Attr("class", () => "pointer-events-none relative w-full group-data-[disabled=true]/md-sl:opacity-38 " + ControlHeightH()),
                // Inactive track(s)
                When(
                    () => Centered.Value,
                    () => Div(
                        Class("contents"),
                        Div(
                            Attr("data-slot", "md-slider-inactive-start"),
                            Attr("class", () => "absolute inset-y-0 my-auto rounded-s-m3-full rounded-e-m3-xs bg-m3-secondary-container " + TrackThicknessH() + " " + MotionTrackH()),
                            Style(CenteredLeftInactiveStyleH)),
                        Div(
                            Attr("data-slot", "md-slider-inactive"),
                            Attr("class", () => "absolute inset-y-0 my-auto rounded-s-m3-xs rounded-e-m3-full bg-m3-secondary-container " + TrackThicknessH() + " " + MotionTrackH()),
                            Style(CenteredRightInactiveStyleH)))),
                When(
                    () => !Centered.Value,
                    () => Div(
                        Attr("data-slot", "md-slider-inactive"),
                        Attr("class", () => "absolute inset-y-0 my-auto rounded-s-m3-xs rounded-e-m3-full bg-m3-secondary-container " + TrackThicknessH() + " " + MotionTrackH()),
                        Style(InactiveStyleH),
                        When(
                            () => !Discrete.Value && !HasInsetIcons(),
                            () => Span(Class("absolute end-1.5 top-1/2 size-1 -translate-y-1/2 rounded-m3-full bg-m3-primary"))))),
                // Active track
                Div(
                    Attr("data-slot", "md-slider-active"),
                    Attr("class", () => "absolute inset-y-0 my-auto bg-m3-primary " + TrackThicknessH() + " " + ActiveRadiusH() + " " + MotionTrackH()),
                    Style(ActiveStyleH)),
                // Inset leading icon (smoothly hides when thumb approaches)
                When(
                    () => HasInsetIcons() && (LeadingIcon is not null || LeadingInactiveIcon is not null),
                    () => Span(
                        Attr("data-slot", "md-slider-leading-icon"),
                        Attr("class", () =>
                        {
                            var pct = PctD();
                            var near = pct < 12;
                            var onActive = pct >= 12;
                            return "pointer-events-none absolute start-2.5 top-1/2 z-10 inline-flex -translate-y-1/2 items-center justify-center [&>svg]:size-4 transition-[opacity,transform,color] duration-150 ease-m3-fast-effects motion-reduce:transition-none "
                                + (near ? "opacity-0 scale-75 " : "opacity-100 scale-100 ")
                                + (onActive ? "text-m3-on-primary" : "text-m3-on-secondary-container");
                        }),
                        new Show(
                            () => PctD() >= 12 || LeadingInactiveIcon is null,
                            () => LeadingIcon is not null ? Span(Class("contents"), LeadingIcon) : Span(),
                            () => LeadingInactiveIcon is not null ? Span(Class("contents"), LeadingInactiveIcon) : Span()))),
                // Inset trailing icon (smoothly hides when thumb approaches)
                When(
                    () => HasInsetIcons() && (TrailingIcon is not null || TrailingInactiveIcon is not null),
                    () => Span(
                        Attr("data-slot", "md-slider-trailing-icon"),
                        Attr("class", () =>
                        {
                            var pct = PctD();
                            var near = pct > 88;
                            var onActive = pct > 94;
                            return "pointer-events-none absolute end-2.5 top-1/2 z-10 inline-flex -translate-y-1/2 items-center justify-center [&>svg]:size-4 transition-[opacity,transform,color] duration-150 ease-m3-fast-effects motion-reduce:transition-none "
                                + (near ? "opacity-0 scale-75 " : "opacity-100 scale-100 ")
                                + (onActive ? "text-m3-on-primary" : "text-m3-on-secondary-container");
                        }),
                        new Show(
                            () => PctD() > 94 || TrailingInactiveIcon is null,
                            () => TrailingIcon is not null ? Span(Class("contents"), TrailingIcon) : Span(),
                            () => TrailingInactiveIcon is not null ? Span(Class("contents"), TrailingInactiveIcon) : Span()))),
                // Discrete ticks
                When(
                    () => Discrete.Value && !HasInsetIcons(),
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
                                Style(() => "inset-inline-start:" + (t == 0 ? "6px" : (t == 100 ? "calc(100% - 6px)" : t.ToString() + "%"))))))),
                // Handle (never shrinks when disabled)
                Div(
                    Attr("data-slot", "md-slider-handle"),
                    Attr("class", () => "absolute top-1/2 w-1 -translate-y-1/2 rounded-m3-full bg-m3-primary " + MotionHandleH()
                        + " group-active/md-sl:w-0.5 group-data-[disabled=true]/md-sl:!w-1 group-has-[:focus-visible]/md-sl:ring-4 group-has-[:focus-visible]/md-sl:ring-m3-primary/35 "
                        + ControlHeightH()),
                    Style(() => "inset-inline-start:calc(" + FmtNum(PctD()) + "% - 2px)"))),
            When(() => Labelled.Value, () => BuildPopupH(PctD, () => FormatVal(active.Value))),
            Input(
                Type("range"),
                Attr("data-slot", "md-slider-input"),
                Attr("min", () => FmtNum(Min.Value)),
                Attr("max", () => FmtNum(Max.Value)),
                Attr("step", () => Step.Value <= 0 ? "any" : FmtNum(Step.Value)),
                Attr("aria-label", () => string.IsNullOrWhiteSpace(AriaLabel.Value) ? "Slider" : AriaLabel.Value),
                Attr("disabled", () => Disabled.Value ? "" : null),
                Html.Value(() => FmtNum(Math.Clamp(active.Value, Min.Value, Max.Value))),
                OnInput(ApplySingle),
                OnChange(ApplySingle),
                On("pointerdown", _ => { if (!Disabled.Value) { pointerDown.Value = true; dragging.Value = false; } }),
                On("pointermove", _ => { if (pointerDown.Value) dragging.Value = true; }),
                On("pointerup", _ => { pointerDown.Value = false; dragging.Value = false; }),
                On("pointercancel", _ => { pointerDown.Value = false; dragging.Value = false; }),
                On("focus", _ => focused.Value = true),
                On("blur", _ => focused.Value = false),
                Class("absolute inset-0 m-0 h-full w-full cursor-pointer appearance-none opacity-0 disabled:cursor-not-allowed [&::-webkit-slider-thumb]:h-11 [&::-webkit-slider-thumb]:w-1 [&::-webkit-slider-thumb]:appearance-none [&::-moz-range-thumb]:h-11 [&::-moz-range-thumb]:w-1")));

        Node BuildVertical() => Div(
            Attr("data-slot", "md-slider-control"),
            Attr("class", () => "relative flex h-52 items-center justify-center " + ControlWidthV()),
            Div(
                Attr("aria-hidden", "true"),
                Attr("class", () => "pointer-events-none relative h-full group-data-[disabled=true]/md-sl:opacity-38 " + ControlWidthV()),
                Div(
                    Attr("data-slot", "md-slider-inactive"),
                    Attr("class", () => "absolute inset-x-0 mx-auto rounded-t-m3-full rounded-b-m3-xs bg-m3-secondary-container " + TrackThicknessV() + " " + MotionTrackV()),
                    Style(() => "top:0;bottom:min(100%,calc(" + FmtNum(PctD()) + "% + 8px))"),
                    Span(Class("absolute inset-x-0 top-1.5 mx-auto size-1 rounded-m3-full bg-m3-primary"))),
                Div(
                    Attr("data-slot", "md-slider-active"),
                    Attr("class", () => "absolute inset-x-0 bottom-0 mx-auto rounded-b-m3-full rounded-t-m3-xs bg-m3-primary " + TrackThicknessV() + " " + MotionTrackV()),
                    Style(() => "height:max(0px,calc(" + FmtNum(PctD()) + "% - 8px))")),
                Div(
                    Attr("data-slot", "md-slider-handle"),
                    Attr("class", () => "absolute inset-x-0 mx-auto h-1 rounded-m3-full bg-m3-primary " + MotionHandleV()
                        + " group-active/md-sl:h-0.5 group-data-[disabled=true]/md-sl:!h-1 group-has-[:focus-visible]/md-sl:ring-4 group-has-[:focus-visible]/md-sl:ring-m3-primary/35 "
                        + ControlWidthV()),
                    Style(() => "bottom:calc(" + FmtNum(PctD()) + "% - 2px)"))),
            When(() => Labelled.Value, BuildPopupV),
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
                OnInput(ApplySingle),
                OnChange(ApplySingle),
                On("pointerdown", _ => { if (!Disabled.Value) { pointerDown.Value = true; dragging.Value = false; } }),
                On("pointermove", _ => { if (pointerDown.Value) dragging.Value = true; }),
                On("pointerup", _ => { pointerDown.Value = false; dragging.Value = false; }),
                On("pointercancel", _ => { pointerDown.Value = false; dragging.Value = false; }),
                On("focus", _ => focused.Value = true),
                On("blur", _ => focused.Value = false),
                Style("writing-mode:vertical-lr;direction:rtl"),
                Class("absolute inset-0 m-0 h-full w-full cursor-pointer appearance-none opacity-0 disabled:cursor-not-allowed")));

        return Div(
            Attr("data-slot", "md-slider"),
            Attr("data-size", () => NormalizeSize(Size.Value)),
            Attr("data-orientation", () => NormalizeOrientation(Orientation.Value)),
            Attr("data-discrete", () => Discrete.Value ? "true" : "false"),
            Attr("data-centered", () => Centered.Value ? "true" : "false"),
            Attr("data-range", () => Range.Value ? "true" : null),
            Attr("data-disabled", () => Disabled.Value ? "true" : null),
            On("mouseenter", _ => hovered.Value = true),
            On("mouseleave", _ => { hovered.Value = false; pointerDown.Value = false; dragging.Value = false; }),
            Splat([
                Attr("class", () => IsVertical()
                    ? "group/md-sl relative inline-flex flex-col items-center gap-2 select-none"
                    : "group/md-sl relative flex w-full items-center gap-3 select-none"),
                .. Attributes
            ]),
            new Show(
                () => Range.Value,
                BuildRangeHorizontal,
                () => Div(Class("contents"), new Show(IsVertical, BuildVertical, BuildHorizontal))),
            When(
                () => ShowValue.Value,
                () => Span(
                    Attr("data-slot", "md-slider-value"),
                    Attr("class", () => Range.Value
                        ? "w-16 shrink-0 text-center text-sm font-medium text-m3-on-surface-variant tabular-nums"
                        : "w-11 shrink-0 text-center text-sm font-medium text-m3-on-surface-variant tabular-nums"),
                    Text(() => Range.Value
                        ? FormatVal(Math.Min(startSig.Value, endSig.Value)) + "–" + FormatVal(Math.Max(startSig.Value, endSig.Value))
                        : FormatVal(active.Value)))));
    }

    private static string FmtNum(double v) =>
        v.ToString("0.####", CultureInfo.InvariantCulture);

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
