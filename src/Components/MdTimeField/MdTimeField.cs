using System;
using System.Collections.Generic;
using System.Globalization;
using NetWasm.UI;
using NetWasm.UI.Forms;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive time field powered by <see cref="P.Popover"/> (zero ugly native browser time popup).
/// Renders an M3E outlined or filled field trigger with a scrollable hour/minute selector (24-hour or 12-hour AM/PM).
/// </summary>
public sealed class MdTimeField : Component
{
    /// <summary>Field style: <c>outlined</c> (default) or <c>filled</c>.</summary>
    public Prop<string> Variant { get; set; } = "outlined";

    /// <summary>Visible field label.</summary>
    public Prop<string?> Label { get; set; }

    /// <summary>Placeholder shown when no time is selected.</summary>
    public Prop<string> Placeholder { get; set; } = "Select time";

    /// <summary>Helper or validation text below the field.</summary>
    public Prop<string?> SupportingText { get; set; }

    /// <summary>Minimum selectable time in <c>"HH:mm"</c> format (e.g. <c>"08:00"</c>).</summary>
    public Prop<string?> Min { get; set; }

    /// <summary>Maximum selectable time in <c>"HH:mm"</c> format (e.g. <c>"18:00"</c>).</summary>
    public Prop<string?> Max { get; set; }

    /// <summary>Minute granularity in seconds (e.g. <c>900</c> = 15 min, <c>300</c> = 5 min). Defaults to <c>300</c> (5 min).</summary>
    public Prop<int?> Step { get; set; }

    /// <summary>Uses 24-hour clock when <c>true</c> (default), or 12-hour clock with AM/PM toggle when <c>false</c>.</summary>
    public Prop<bool> Use24Hour { get; set; } = true;

    /// <summary>Shows a leading clock icon inside the trigger.</summary>
    public Prop<bool> ShowClockIcon { get; set; } = true;

    /// <summary>Applies M3 error styling.</summary>
    public Prop<bool> Error { get; set; } = false;

    /// <summary>Disables interaction.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Shows a clear button when a time is selected.</summary>
    public Prop<bool> Clearable { get; set; } = false;

    /// <summary>Stretches the field to full container width.</summary>
    public Prop<bool> FullWidth { get; set; } = true;

    /// <summary>Controlled normalized time string (<c>"HH:mm"</c>).</summary>
    public Signal<string>? Value { get; set; }

    /// <summary>Optional <c>NetWasm.UI.Forms</c> string field binding.</summary>
    public Field<string>? Field { get; set; }

    /// <summary>Initial time value when uncontrolled (e.g. <c>"09:30"</c>).</summary>
    public string DefaultValue { get; set; } = "";

    /// <summary>Callback invoked when the selected time changes.</summary>
    public Action<string>? OnValueChange { get; set; }

    internal static bool TryParseTime(string? text, out int hour, out int minute)
    {
        hour = 0;
        minute = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var parts = text!.Trim().Split(':');
        if (parts.Length < 2) return false;
        if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out hour)) return false;
        if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out minute)) return false;
        return hour >= 0 && hour <= 23 && minute >= 0 && minute <= 59;
    }

    internal static string FormatTime24(int hour, int minute) =>
        hour.ToString("00", CultureInfo.InvariantCulture) + ":" + minute.ToString("00", CultureInfo.InvariantCulture);

    internal static string FormatDisplay(string? value, bool use24Hour)
    {
        if (!TryParseTime(value, out var h, out var m)) return "";
        if (use24Hour) return FormatTime24(h, m);
        var suffix = h >= 12 ? "PM" : "AM";
        var h12 = h % 12;
        if (h12 == 0) h12 = 12;
        return h12.ToString(CultureInfo.InvariantCulture) + ":" + m.ToString("00", CultureInfo.InvariantCulture) + " " + suffix;
    }

    internal static int ResolveMinuteStep(int? stepSeconds)
    {
        if (stepSeconds is not int s || s <= 0) return 5;
        var mins = Math.Max(1, s / 60);
        return Math.Min(30, mins);
    }

    internal static Node BuildTimeColumns(
        Func<int> getHour,
        Func<int> getMinute,
        Action<int, int> onPick,
        Func<bool> use24Hour,
        Func<int> stepMinutes,
        Func<string?>? minTime = null,
        Func<string?>? maxTime = null,
        string listHeightClass = "h-48")
    {
        bool IsAllowed(int h, int m)
        {
            var total = h * 60 + m;
            if (minTime is not null && TryParseTime(minTime(), out var minH, out var minM) && total < minH * 60 + minM) return false;
            if (maxTime is not null && TryParseTime(maxTime(), out var maxH, out var maxM) && total > maxH * 60 + maxM) return false;
            return true;
        }

        bool IsHourAllowed(int h)
        {
            var step = Math.Max(1, stepMinutes());
            for (var m = 0; m < 60; m += step)
            {
                if (IsAllowed(h, m)) return true;
            }
            return false;
        }

        var hours24 = new int[24];
        for (var i = 0; i < 24; i++) hours24[i] = i;

        var hours12 = new int[12];
        for (var i = 0; i < 12; i++) hours12[i] = i + 1;

        List<int> MinutesList()
        {
            var step = Math.Max(1, stepMinutes());
            var list = new List<int>();
            for (var m = 0; m < 60; m += step) list.Add(m);
            return list;
        }

        return Div(
            Class("flex items-stretch gap-2"),
            // Hours column
            Div(
                Class("flex flex-col gap-1"),
                Span(Class("px-2 text-center text-[11px] font-medium text-m3-on-surface-variant"), "Hour"),
                Div(
                    Attr("role", "listbox"),
                    Attr("aria-label", "Hours"),
                    Class("flex " + listHeightClass + " w-16 flex-col gap-0.5 overflow-y-auto rounded-m3-md bg-m3-surface-container p-1"),
                    new Show(
                        use24Hour,
                        () => Div(Class("contents"), Spread(Array.ConvertAll(hours24, h => (Content)Button(
                            Type("button"),
                            Attr("data-hour", h.ToString(CultureInfo.InvariantCulture)),
                            Attr("aria-selected", () => getHour() == h ? "true" : "false"),
                            Attr("disabled", () => !IsHourAllowed(h) ? "" : null),
                            Attr("class", () =>
                                "flex h-8 shrink-0 cursor-pointer items-center justify-center rounded-m3-sm text-sm tabular-nums transition-colors duration-150 outline-none focus-visible:ring-2 focus-visible:ring-m3-primary disabled:pointer-events-none disabled:opacity-35 " +
                                (getHour() == h
                                    ? "bg-m3-primary font-semibold text-m3-on-primary"
                                    : "text-m3-on-surface hover:bg-m3-on-surface/8")),
                            On("click", () =>
                            {
                                var curM = getMinute();
                                if (!IsAllowed(h, curM))
                                {
                                    foreach (var candidate in MinutesList())
                                    {
                                        if (IsAllowed(h, candidate)) { curM = candidate; break; }
                                    }
                                }
                                onPick(h, curM);
                            }),
                            h.ToString("00", CultureInfo.InvariantCulture))))),
                        () => Div(Class("contents"), Spread(Array.ConvertAll(hours12, h12 => (Content)Button(
                            Type("button"),
                            Attr("aria-selected", () =>
                            {
                                var cur12 = getHour() % 12;
                                if (cur12 == 0) cur12 = 12;
                                return cur12 == h12 ? "true" : "false";
                            }),
                            Attr("class", () =>
                            {
                                var cur12 = getHour() % 12;
                                if (cur12 == 0) cur12 = 12;
                                return "flex h-8 shrink-0 cursor-pointer items-center justify-center rounded-m3-sm text-sm tabular-nums transition-colors duration-150 outline-none focus-visible:ring-2 focus-visible:ring-m3-primary " +
                                    (cur12 == h12
                                        ? "bg-m3-primary font-semibold text-m3-on-primary"
                                        : "text-m3-on-surface hover:bg-m3-on-surface/8");
                            }),
                            On("click", () =>
                            {
                                var isPm = getHour() >= 12;
                                var next24 = (h12 % 12) + (isPm ? 12 : 0);
                                onPick(next24, getMinute());
                            }),
                            h12.ToString("00", CultureInfo.InvariantCulture)))))))),
            // Minutes column
            Div(
                Class("flex flex-col gap-1"),
                Span(Class("px-2 text-center text-[11px] font-medium text-m3-on-surface-variant"), "Min"),
                Div(
                    Attr("role", "listbox"),
                    Attr("aria-label", "Minutes"),
                    Class("flex " + listHeightClass + " w-16 flex-col gap-0.5 overflow-y-auto rounded-m3-md bg-m3-surface-container p-1"),
                    new For<int, int>(
                        MinutesList,
                        m => m,
                        m => Button(
                            Type("button"),
                            Attr("data-minute", m.ToString(CultureInfo.InvariantCulture)),
                            Attr("aria-selected", () => getMinute() == m ? "true" : "false"),
                            Attr("disabled", () => !IsAllowed(getHour(), m) ? "" : null),
                            Attr("class", () =>
                                "flex " + (MinutesList().Count <= 6 ? "min-h-8 flex-1" : "h-8 shrink-0") + " cursor-pointer items-center justify-center rounded-m3-sm text-sm tabular-nums transition-colors duration-150 outline-none focus-visible:ring-2 focus-visible:ring-m3-primary disabled:pointer-events-none disabled:opacity-35 " +
                                (getMinute() == m
                                    ? "bg-m3-primary font-semibold text-m3-on-primary"
                                    : "text-m3-on-surface hover:bg-m3-on-surface/8")),
                            On("click", () => onPick(getHour(), m)),
                            m.ToString("00", CultureInfo.InvariantCulture))))),
            // Optional AM / PM column
            When(
                () => !use24Hour(),
                () => Div(
                    Class("flex flex-col gap-1"),
                    Span(Class("px-1 text-center text-[11px] font-medium text-m3-on-surface-variant"), "Period"),
                    Div(
                        Class("flex flex-col gap-1 rounded-m3-md bg-m3-surface-container p-1"),
                        Button(
                            Type("button"),
                            Attr("aria-pressed", () => getHour() < 12 ? "true" : "false"),
                            Attr("class", () =>
                                "flex h-9 w-12 cursor-pointer items-center justify-center rounded-m3-sm text-xs font-semibold transition-colors duration-150 " +
                                (getHour() < 12
                                    ? "bg-m3-tertiary-container text-m3-on-tertiary-container"
                                    : "text-m3-on-surface-variant hover:bg-m3-on-surface/8")),
                            On("click", () =>
                            {
                                var h = getHour();
                                if (h >= 12) onPick(h - 12, getMinute());
                            }),
                            "AM"),
                        Button(
                            Type("button"),
                            Attr("aria-pressed", () => getHour() >= 12 ? "true" : "false"),
                            Attr("class", () =>
                                "flex h-9 w-12 cursor-pointer items-center justify-center rounded-m3-sm text-xs font-semibold transition-colors duration-150 " +
                                (getHour() >= 12
                                    ? "bg-m3-tertiary-container text-m3-on-tertiary-container"
                                    : "text-m3-on-surface-variant hover:bg-m3-on-surface/8")),
                            On("click", () =>
                            {
                                var h = getHour();
                                if (h < 12) onPick(h + 12, getMinute());
                            }),
                            "PM")))));
    }

    protected override Node Build()
    {
        var field = Field;
        var signal = Value ?? new Signal<string>(field?.Value ?? DefaultValue);
        if (field is not null)
        {
            _ = new Effect(() =>
            {
                var next = field.Value ?? "";
                if (signal.Peek() != next) signal.Value = next;
            });
        }

        var open = new Signal<bool>(false);
        var variantProp = Variant;
        var labelProp = Label;
        var placeholderProp = Placeholder;
        var supportingProp = SupportingText;
        var minProp = Min;
        var maxProp = Max;
        var stepProp = Step;
        var use24Prop = Use24Hour;
        var clockProp = ShowClockIcon;
        var errorProp = Error;
        var disabledProp = Disabled;
        var clearableProp = Clearable;
        var fullWidthProp = FullWidth;
        var onChange = OnValueChange;

        void SetValue(string next)
        {
            signal.Value = next;
            if (field is not null && field.Value != next) field.Value = next;
            onChange?.Invoke(next);
        }

        int CurrentHour() => TryParseTime(signal.Value, out var h, out _) ? h : 9;
        int CurrentMinute() => TryParseTime(signal.Value, out _, out var m) ? m : 0;

        var triggerButton = new P.PopoverTrigger
        {
            ChildContent = new Slot(() => Spread(
                When(
                    () => clockProp.Value,
                    () => SvgEl("svg",
                        Attr("viewBox", "0 0 24 24"),
                        Attr("fill", "none"),
                        Attr("stroke", "currentColor"),
                        Attr("stroke-width", "2"),
                        Attr("stroke-linecap", "round"),
                        Attr("stroke-linejoin", "round"),
                        Attr("aria-hidden", "true"),
                        Class("size-5 shrink-0 text-m3-on-surface-variant"),
                        SvgEl("circle", Attr("cx", "12"), Attr("cy", "12"), Attr("r", "10")),
                        SvgEl("polyline", Attr("points", "12 6 12 12 16 14")))),
                Span(
                    Class("flex min-w-0 flex-1 flex-col items-start gap-0.5 text-start"),
                    When(
                        () => !string.IsNullOrWhiteSpace(labelProp.Value),
                        () => Span(
                            Attr("data-slot", "md-time-field-label"),
                            Attr("class", () => "text-xs font-medium " + (errorProp.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                            Text(() => labelProp.Value ?? ""))),
                    Span(
                        Attr("data-slot", "md-time-field-value"),
                        Attr("class", () =>
                        {
                            var has = TryParseTime(signal.Value, out _, out _);
                            return has
                                ? "text-base tabular-nums text-m3-on-surface"
                                : "text-base text-m3-on-surface-variant/70";
                        }),
                        Text(() =>
                        {
                            var formatted = FormatDisplay(signal.Value, use24Prop.Value);
                            return formatted.Length > 0 ? formatted : placeholderProp.Value;
                        }))),
                SvgEl("svg",
                    Attr("viewBox", "0 0 24 24"),
                    Attr("fill", "none"),
                    Attr("stroke", "currentColor"),
                    Attr("stroke-width", "2"),
                    Attr("stroke-linecap", "round"),
                    Attr("stroke-linejoin", "round"),
                    Attr("aria-hidden", "true"),
                    Class("size-4 shrink-0 text-m3-on-surface-variant"),
                    SvgEl("path", Attr("d", "m6 9 6 6 6-6"))))),
            Attributes =
            [
                Attr("data-slot", "md-time-field"),
                Attr("aria-invalid", () => errorProp.Value ? "true" : null),
                Attr("disabled", () => disabledProp.Value ? "" : null),
                Class("flex min-w-0 flex-1 cursor-pointer items-center gap-2 bg-transparent text-start outline-none disabled:cursor-not-allowed"),
                On("keydown", e => { if (e.Key == "ArrowDown" && !disabledProp.Value) open.Value = true; }),
                .. Attributes,
            ],
        };

        var panel = new P.PopoverContent
        {
            Side = "bottom",
            Align = "start",
            SideOffset = 6,
            ChildContent = new Slot(() => Div(
                Class("flex flex-col gap-3 p-3"),
                Div(
                    Class("flex items-center justify-between gap-2 border-b border-m3-outline-variant/60 pb-2"),
                    Span(Class("text-xs font-medium text-m3-on-surface-variant"), "Select time"),
                    Span(
                        Class("text-sm font-semibold tabular-nums text-m3-primary"),
                        Text(() =>
                        {
                            var formatted = FormatDisplay(signal.Value, use24Prop.Value);
                            return formatted.Length > 0 ? formatted : "--:--";
                        }))),
                BuildTimeColumns(
                    CurrentHour,
                    CurrentMinute,
                    (h, m) => SetValue(FormatTime24(h, m)),
                    () => use24Prop.Value,
                    () => ResolveMinuteStep(stepProp.Value),
                    () => minProp.Value,
                    () => maxProp.Value),
                Div(
                    Class("flex items-center justify-between gap-2 border-t border-m3-outline-variant/60 pt-2"),
                    When(
                        () => clearableProp.Value && !string.IsNullOrEmpty(signal.Value),
                        () => Button(
                            Type("button"),
                            Class("cursor-pointer rounded-m3-full px-3 py-1.5 text-xs font-medium text-m3-on-surface-variant hover:bg-m3-on-surface/8"),
                            On("click", () => { SetValue(""); open.Value = false; }),
                            "Clear")),
                    Div(Class("flex-1")),
                    Button(
                        Type("button"),
                        Class("cursor-pointer rounded-m3-full bg-m3-primary px-3.5 py-1.5 text-xs font-medium text-m3-on-primary hover:opacity-90"),
                        On("click", () => open.Value = false),
                        "Done")))),
            Attributes =
            [
                Attr("data-slot", "md-time-field-content"),
                Attr("aria-label", () => labelProp.Value ?? "Select time"),
                Class("z-50 w-auto rounded-m3-lg border border-m3-outline-variant bg-m3-surface-container-high text-m3-on-surface shadow-m3-2 outline-none"),
            ],
        };

        return Div(
            Attr("data-slot", "md-time-field-root"),
            Attr("class", () => "flex flex-col gap-1 " + (fullWidthProp.Value ? "w-full" : "w-72")),
            new P.Popover
            {
                Open = open,
                ChildContent = new Slot(() => Spread(
                    Div(
                        Attr("class", () => MdTextField.ContainerClasses(variantProp.Value, errorProp.Value, disabledProp.Value)),
                        triggerButton,
                        When(
                            () => clearableProp.Value && !disabledProp.Value && TryParseTime(signal.Value, out _, out _),
                            () => Button(
                                Type("button"),
                                Attr("data-slot", "md-time-field-clear"),
                                Attr("aria-label", "Clear time"),
                                Class("inline-flex size-8 shrink-0 cursor-pointer items-center justify-center rounded-m3-full text-m3-on-surface-variant transition-colors duration-150 hover:bg-m3-on-surface/8 focus-visible:ring-2 focus-visible:ring-m3-primary"),
                                On("click", () => { SetValue(""); open.Value = false; }),
                                SvgEl("svg",
                                    Attr("viewBox", "0 0 24 24"),
                                    Attr("fill", "none"),
                                    Attr("stroke", "currentColor"),
                                    Attr("stroke-width", "2"),
                                    Attr("stroke-linecap", "round"),
                                    Attr("aria-hidden", "true"),
                                    Class("size-4"),
                                    SvgEl("path", Attr("d", "M6 6l12 12M18 6 6 18")))))),
                    panel)),
            },
            When(
                () => !string.IsNullOrWhiteSpace(supportingProp.Value),
                () => Span(
                    Attr("data-slot", "md-time-field-supporting"),
                    Attr("class", () => "px-4 text-xs " + (errorProp.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                    Text(() => supportingProp.Value ?? ""))));
    }
}
