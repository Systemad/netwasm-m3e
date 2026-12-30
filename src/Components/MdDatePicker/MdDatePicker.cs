// Adapted from NetWasm.UI.Kit (MIT License, https://github.com/matengo/NetWasm.UI.Kit) for Material Design 3 Expressive.
using System;
using System.Collections.Generic;
using System.Globalization;
using NetWasm.UI;
using NetWasm.UI.Forms;
using NetWasm.UI.Reactive;
using NwUi.Icons;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace NetWasm.M3E;

/// <summary>
/// Material Design 3 Expressive date picker powered by <see cref="P.Popover"/> and <see cref="MdCalendar"/>.
/// Supports <see cref="Value"/>, <see cref="Field"/>, <see cref="DefaultValue"/>, min/max bounds, month/year dropdowns, and clearing.
/// </summary>
public sealed class MdDatePicker : Component
{
    public Prop<string> Variant { get; set; } = "outlined";
    public Prop<string?> Label { get; set; }
    public string Placeholder { get; set; } = "Pick a date";
    public Prop<string?> SupportingText { get; set; }
    public Prop<bool> Error { get; set; } = false;
    public Prop<bool> Disabled { get; set; } = false;
    public Prop<bool> FullWidth { get; set; } = true;

    public Signal<DateTime?>? Value { get; set; }
    public DateTime? DefaultValue { get; set; }
    public Field<DateTime?>? Field { get; set; }
    public Action<DateTime?>? OnValueChange { get; set; }
    public bool Clearable { get; set; }
    public Prop<DateTime?> Min { get; set; }
    public Prop<DateTime?> Max { get; set; }
    public Func<DateTime, bool>? IsDisabled { get; set; }
    public DateTime? Today { get; set; }
    public bool Dropdowns { get; set; }
    public bool ShowWeekNumbers { get; set; }
    public MdCalendarLanguage? Language { get; set; }
    public Prop<string?> Dir { get; set; }

    protected override Node Build()
    {
        var field = Field;
        var signal = Value ?? new Signal<DateTime?>(field?.Value ?? DefaultValue);
        if (field is not null)
        {
            _ = new Effect(() =>
            {
                if (signal.Peek() != field.Value) signal.Value = field.Value;
            });
        }

        var changed = OnValueChange;
        Func<DateTime?> get = () => signal.Value;
        void Set(DateTime? day)
        {
            signal.Value = day;
            if (field is not null) field.Value = day;
            changed?.Invoke(day);
        }

        var open = new Signal<bool>(false);
        var options = new CalendarOptions(Min, Max, IsDisabled, Today, Dropdowns, ShowWeekNumbers, Language, Dir);
        var grid = new CalendarGrid(options, new CalendarSingle(get, day =>
        {
            Set(day);
            open.Value = false;
        }));

        return MdDatePickerFrame.Build(
            "md-date-picker",
            Variant, Label, Placeholder, SupportingText, Error, Disabled, FullWidth,
            open,
            () => get() is { } day ? options.Language.DateText(day) : null,
            () => Div(
                Class("flex flex-col"),
                grid.Build("calendar", Array.Empty<Content>()),
                Clearable
                    ? Div(
                        Class("flex justify-end border-t border-m3-outline-variant/60 px-3 py-2"),
                        Button(
                            Type("button"),
                            Class("cursor-pointer rounded-m3-full px-3 py-1 text-xs font-medium text-m3-on-surface-variant hover:bg-m3-on-surface/8"),
                            On("click", () => { Set(null); open.Value = false; }),
                            options.Language.Clear))
                    : Spread()),
            Attributes);
    }
}

/// <summary>
/// Material Design 3 Expressive date-range picker powered by <see cref="P.Popover"/> and <see cref="MdRangeCalendar"/>.
/// Updates <see cref="Value"/> and closes once both start and end dates are picked.
/// </summary>
public sealed class MdDateRangePicker : Component
{
    public Prop<string> Variant { get; set; } = "outlined";
    public Prop<string?> Label { get; set; }
    public string Placeholder { get; set; } = "Pick a date range";
    public Prop<string?> SupportingText { get; set; }
    public Prop<bool> Error { get; set; } = false;
    public Prop<bool> Disabled { get; set; } = false;
    public Prop<bool> FullWidth { get; set; } = true;

    public Signal<MdDateRange?>? Value { get; set; }
    public MdDateRange? DefaultValue { get; set; }
    public Field<MdDateRange?>? Field { get; set; }
    public Action<MdDateRange?>? OnValueChange { get; set; }
    public bool Clearable { get; set; }
    public Prop<DateTime?> Min { get; set; }
    public Prop<DateTime?> Max { get; set; }
    public Func<DateTime, bool>? IsDisabled { get; set; }
    public DateTime? Today { get; set; }
    public bool Dropdowns { get; set; }
    public bool ShowWeekNumbers { get; set; }
    public MdCalendarLanguage? Language { get; set; }
    public Prop<string?> Dir { get; set; }

    protected override Node Build()
    {
        var field = Field;
        var signal = Value ?? new Signal<MdDateRange?>(field?.Value ?? DefaultValue);
        if (field is not null)
        {
            _ = new Effect(() =>
            {
                if (!Nullable.Equals(signal.Peek(), field.Value)) signal.Value = field.Value;
            });
        }

        var changed = OnValueChange;
        Func<MdDateRange?> get = () => signal.Value;
        void Set(MdDateRange? range)
        {
            signal.Value = range;
            if (field is not null) field.Value = range;
            changed?.Invoke(range);
        }

        var open = new Signal<bool>(false);
        var options = new CalendarOptions(Min, Max, IsDisabled, Today, Dropdowns, ShowWeekNumbers, Language, Dir);
        var grid = new CalendarGrid(options, new CalendarPeriod(get, range =>
        {
            Set(range);
            open.Value = false;
        }));

        return MdDatePickerFrame.Build(
            "md-date-range-picker",
            Variant, Label, Placeholder, SupportingText, Error, Disabled, FullWidth,
            open,
            () => get() is { } r ? options.Language.DateText(r.From) + " – " + options.Language.DateText(r.To) : null,
            () => Div(
                Class("flex flex-col"),
                grid.Build("range-calendar", Array.Empty<Content>()),
                Clearable
                    ? Div(
                        Class("flex justify-end border-t border-m3-outline-variant/60 px-3 py-2"),
                        Button(
                            Type("button"),
                            Class("cursor-pointer rounded-m3-full px-3 py-1 text-xs font-medium text-m3-on-surface-variant hover:bg-m3-on-surface/8"),
                            On("click", () => { Set(null); open.Value = false; }),
                            options.Language.Clear))
                    : Spread()),
            Attributes);
    }
}

/// <summary>
/// Material Design 3 Expressive date &amp; time picker combining <see cref="MdCalendar"/> and the M3E hour/minute selector in one popover.
/// </summary>
public sealed class MdDateTimePicker : Component
{
    public Prop<string> Variant { get; set; } = "outlined";
    public Prop<string?> Label { get; set; }
    public string Placeholder { get; set; } = "Pick date & time";
    public Prop<string?> SupportingText { get; set; }
    public Prop<bool> Error { get; set; } = false;
    public Prop<bool> Disabled { get; set; } = false;
    public Prop<bool> FullWidth { get; set; } = true;

    /// <summary>Controlled date + time value.</summary>
    public Signal<DateTime?>? Value { get; set; }
    public DateTime? DefaultValue { get; set; }
    public Field<DateTime?>? Field { get; set; }
    public Action<DateTime?>? OnValueChange { get; set; }
    public bool Clearable { get; set; }
    public Prop<bool> Use24Hour { get; set; } = true;
    /// <summary>Minute granularity in seconds (defaults to 300 = 5 minutes).</summary>
    public Prop<int?> Step { get; set; }
    public Prop<DateTime?> Min { get; set; }
    public Prop<DateTime?> Max { get; set; }
    public Func<DateTime, bool>? IsDisabled { get; set; }
    public DateTime? Today { get; set; }
    public bool Dropdowns { get; set; }
    public MdCalendarLanguage? Language { get; set; }
    public Prop<string?> Dir { get; set; }

    protected override Node Build()
    {
        var field = Field;
        var signal = Value ?? new Signal<DateTime?>(field?.Value ?? DefaultValue);
        if (field is not null)
        {
            _ = new Effect(() =>
            {
                if (signal.Peek() != field.Value) signal.Value = field.Value;
            });
        }

        var changed = OnValueChange;
        var use24Prop = Use24Hour;
        var stepProp = Step;
        var open = new Signal<bool>(false);
        var options = new CalendarOptions(Min, Max, IsDisabled, Today, Dropdowns, false, Language, Dir);

        void Set(DateTime? next)
        {
            signal.Value = next;
            if (field is not null) field.Value = next;
            changed?.Invoke(next);
        }

        int CurrentHour() => signal.Value?.Hour ?? 9;
        int CurrentMinute() => signal.Value?.Minute ?? 0;

        var grid = new CalendarGrid(options, new CalendarSingle(
            () => signal.Value?.Date,
            day =>
            {
                var cur = signal.Peek();
                var h = cur?.Hour ?? 9;
                var m = cur?.Minute ?? 0;
                Set(new DateTime(day.Year, day.Month, day.Day, h, m, 0));
            }));

        string? FormatDateTime()
        {
            if (signal.Value is not { } dt) return null;
            var timeStr = MdTimeField.FormatDisplay(MdTimeField.FormatTime24(dt.Hour, dt.Minute), use24Prop.Value);
            return options.Language.DateText(dt.Date) + ", " + timeStr;
        }

        return MdDatePickerFrame.Build(
            "md-date-time-picker",
            Variant, Label, Placeholder, SupportingText, Error, Disabled, FullWidth,
            open,
            FormatDateTime,
            () => Div(
                Class("flex flex-col"),
                Div(
                    Class("flex flex-col divide-y divide-m3-outline-variant/60 sm:flex-row sm:divide-x sm:divide-y-0"),
                    grid.Build("calendar", Array.Empty<Content>()),
                    Div(
                        Class("flex flex-col justify-center p-3"),
                        MdTimeField.BuildTimeColumns(
                            CurrentHour,
                            CurrentMinute,
                            (h, m) =>
                            {
                                var baseDate = signal.Peek()?.Date ?? options.Today;
                                Set(new DateTime(baseDate.Year, baseDate.Month, baseDate.Day, h, m, 0));
                            },
                            () => use24Prop.Value,
                            () => MdTimeField.ResolveMinuteStep(stepProp.Value),
                            listHeightClass: "h-64"))),
                Div(
                    Class("flex items-center justify-between gap-2 border-t border-m3-outline-variant/60 px-3 py-2"),
                    Clearable
                        ? Button(
                            Type("button"),
                            Class("cursor-pointer rounded-m3-full px-3 py-1.5 text-xs font-medium text-m3-on-surface-variant hover:bg-m3-on-surface/8"),
                            On("click", () => { Set(null); open.Value = false; }),
                            options.Language.Clear)
                        : Spread(),
                    Div(Class("flex-1")),
                    Button(
                        Type("button"),
                        Class("cursor-pointer rounded-m3-full bg-m3-primary px-3.5 py-1.5 text-xs font-medium text-m3-on-primary hover:opacity-90"),
                        On("click", () => open.Value = false),
                        "Done"))),
            Attributes);
    }
}

internal static class MdDatePickerFrame
{
    public static Node Build(
        string slot,
        Prop<string> variant,
        Prop<string?> label,
        string placeholder,
        Prop<string?> supportingText,
        Prop<bool> error,
        Prop<bool> disabled,
        Prop<bool> fullWidth,
        Signal<bool> open,
        Func<string?> text,
        Func<Node> panelBody,
        IReadOnlyList<Content> attributes)
    {
        var trigger = new P.PopoverTrigger
        {
            ChildContent = new Slot(() => Spread(
                new Icon { Of = Lucide.Calendar, Attributes = [Class("size-5 shrink-0 text-m3-on-surface-variant")] },
                Span(
                    Class("flex min-w-0 flex-1 flex-col items-start gap-0.5 text-start"),
                    When(
                        () => !string.IsNullOrWhiteSpace(label.Value),
                        () => Span(
                            Attr("class", () => "text-xs font-medium " + (error.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                            Text(() => label.Value ?? ""))),
                    Span(
                        Attr("data-slot", slot + "-value"),
                        Attr("class", () => text() is null
                            ? "truncate text-base text-m3-on-surface-variant/70"
                            : "truncate text-base tabular-nums text-m3-on-surface"),
                        Text(() => text() ?? placeholder))),
                new Icon { Of = Lucide.ChevronDown, Attributes = [Class("size-4 shrink-0 text-m3-on-surface-variant")] })),
            Attributes =
            [
                Attr("data-slot", slot),
                Attr("aria-invalid", () => error.Value ? "true" : null),
                Attr("disabled", () => disabled.Value ? "" : null),
                Attr("class", () => MdTextField.ContainerClasses(variant.Value, error.Value, disabled.Value) + " cursor-pointer text-start"),
                .. attributes,
            ],
        };

        var content = new P.PopoverContent
        {
            Side = "bottom",
            Align = "start",
            SideOffset = 6,
            ChildContent = new Slot(() => panelBody()),
            Attributes =
            [
                Attr("data-slot", slot + "-content"),
                Attr("aria-label", () => label.Value ?? placeholder),
                Class("z-50 w-auto rounded-m3-lg border border-m3-outline-variant bg-m3-surface-container-high text-m3-on-surface shadow-m3-2 outline-none"),
            ],
        };

        return Div(
            Attr("data-slot", slot + "-root"),
            Attr("class", () => "flex flex-col gap-1 " + (fullWidth.Value ? "w-full" : "w-72")),
            new P.Popover
            {
                Open = open,
                ChildContent = new Slot(() => Spread(trigger, content)),
            },
            When(
                () => !string.IsNullOrWhiteSpace(supportingText.Value),
                () => Span(
                    Attr("class", () => "px-4 text-xs " + (error.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                    Text(() => supportingText.Value ?? ""))));
    }
}
