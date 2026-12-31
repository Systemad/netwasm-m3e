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

namespace MaterialExpressive;

/// <summary>A quick-select date range preset displayed beside <see cref="MdDateRangePicker"/>.</summary>
public readonly struct MdDateRangePreset
{
    public MdDateRangePreset(string label, MdDateRange range)
    {
        Label = label;
        Range = range;
    }

    public string Label { get; }
    public MdDateRange Range { get; }

    /// <summary>Creates a trailing N-day preset ending on <paramref name="today"/>.</summary>
    public static MdDateRangePreset LastDays(int days, DateTime? today = null, string? label = null)
    {
        var end = (today ?? MdCalendarClock.Today()).Date;
        var start = end.AddDays(-(Math.Max(1, days) - 1));
        return new MdDateRangePreset(label ?? $"Last {days} days", new MdDateRange(start, end));
    }

    /// <summary>Creates a preset covering the full calendar month containing <paramref name="today"/>.</summary>
    public static MdDateRangePreset ThisMonth(DateTime? today = null, string label = "This month")
    {
        var d = (today ?? MdCalendarClock.Today()).Date;
        var start = new DateTime(d.Year, d.Month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        return new MdDateRangePreset(label, new MdDateRange(start, end));
    }

    /// <summary>Creates a preset covering the previous calendar month.</summary>
    public static MdDateRangePreset LastMonth(DateTime? today = null, string label = "Last month")
    {
        var d = (today ?? MdCalendarClock.Today()).Date;
        var start = new DateTime(d.Year, d.Month, 1).AddMonths(-1);
        var end = start.AddMonths(1).AddDays(-1);
        return new MdDateRangePreset(label, new MdDateRange(start, end));
    }
}

/// <summary>
/// Material Design 3 Expressive date picker powered by <see cref="P.Popover"/> and <see cref="MdCalendar"/>.
/// Supports display <see cref="Format"/> presets (<c>short</c>, <c>long</c>, <c>weekday</c>, <c>iso</c>),
/// optional direct text typing (<see cref="Editable"/>), inline clear button (<see cref="Clearable"/>), and <c>ArrowDown</c> to open.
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

    /// <summary>Display format preset: <c>short</c> (default), <c>long</c>, <c>weekday</c>, or <c>iso</c>.</summary>
    public Prop<string> Format { get; set; } = "short";
    /// <summary>Optional custom date formatter overriding <see cref="Format"/>.</summary>
    public Func<DateTime, string>? FormatDate { get; set; }
    /// <summary>Allows typing a date directly (<c>yyyy-MM-dd</c>) in addition to picking from the calendar popover.</summary>
    public bool Editable { get; set; }
    /// <summary>Shows leading/trailing adjacent-month days (dimmed). Defaults to <c>true</c>.</summary>
    public bool ShowOutsideDays { get; set; } = true;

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

    internal static string FormatWithPreset(DateTime day, string? preset, MdCalendarLanguage lang, Func<DateTime, string>? custom)
    {
        if (custom is not null) return custom(day);
        return preset switch
        {
            "iso" => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            "long" => lang.Months[day.Month - 1] + " " + day.Day.ToString(CultureInfo.InvariantCulture) + ", " + day.Year.ToString(CultureInfo.InvariantCulture),
            "weekday" => MdCalendarLanguage.Short(lang.Weekdays[(int)day.DayOfWeek], 3) + ", " + lang.DateText(day),
            _ => lang.DateText(day),
        };
    }

    internal static bool TryParseTypedDate(string? text, out DateTime day)
    {
        day = default;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var s = text!.Trim();
        return DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day)
            || DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out day);
    }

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
        var formatProp = Format;
        var customFormat = FormatDate;
        Func<DateTime?> get = () => signal.Value;
        void Set(DateTime? day)
        {
            signal.Value = day;
            if (field is not null) field.Value = day;
            changed?.Invoke(day);
        }

        var open = new Signal<bool>(false);
        var options = new CalendarOptions(Min, Max, IsDisabled, Today, Dropdowns, ShowWeekNumbers, Language, Dir, ShowOutsideDays);
        var grid = new CalendarGrid(options, new CalendarSingle(get, day =>
        {
            Set(day);
            open.Value = false;
        }));

        Func<string?> formatted = () => get() is { } day ? FormatWithPreset(day, formatProp.Value, options.Language, customFormat) : null;

        if (Editable)
        {
            var draft = new Signal<string>(formatted() ?? "");
            var typing = new Signal<bool>(false);
            _ = new Effect(() =>
            {
                var committed = formatted() ?? "";
                if (!typing.Peek()) draft.Value = committed;
            });

            void CommitDraft()
            {
                typing.Value = false;
                var raw = draft.Peek().Trim();
                if (raw.Length == 0)
                {
                    if (Clearable) Set(null);
                    else draft.Value = formatted() ?? "";
                    return;
                }
                if (TryParseTypedDate(raw, out var parsed) && options.CanPick(parsed.Date))
                {
                    Set(parsed.Date);
                    draft.Value = FormatWithPreset(parsed.Date, formatProp.Value, options.Language, customFormat);
                }
                else
                {
                    draft.Value = formatted() ?? "";
                }
            }

            return MdDatePickerFrame.BuildEditable(
                "md-date-picker",
                Variant, Label, Placeholder, SupportingText, Error, Disabled, FullWidth,
                open, draft, typing, CommitDraft,
                Clearable ? () => { Set(null); draft.Value = ""; open.Value = false; } : null,
                () => get() is not null,
                () => grid.Build("calendar", Array.Empty<Content>()),
                Attributes);
        }

        return MdDatePickerFrame.Build(
            "md-date-picker",
            Variant, Label, Placeholder, SupportingText, Error, Disabled, FullWidth,
            open,
            formatted,
            Clearable ? () => { Set(null); open.Value = false; } : null,
            () => grid.Build("calendar", Array.Empty<Content>()),
            Attributes);
    }
}

/// <summary>
/// Material Design 3 Expressive date-range picker powered by <see cref="P.Popover"/> and <see cref="MdRangeCalendar"/>.
/// Supports optional quick-select <see cref="Presets"/> sidebar, inline clear button, and closes once both ends are picked.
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

    /// <summary>Optional quick-select presets rendered in a sidebar beside the calendar.</summary>
    public IReadOnlyList<MdDateRangePreset>? Presets { get; set; }
    public bool ShowOutsideDays { get; set; } = true;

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
        var presets = Presets;
        Func<MdDateRange?> get = () => signal.Value;
        void Set(MdDateRange? range)
        {
            signal.Value = range;
            if (field is not null) field.Value = range;
            changed?.Invoke(range);
        }

        var open = new Signal<bool>(false);
        var options = new CalendarOptions(Min, Max, IsDisabled, Today, Dropdowns, ShowWeekNumbers, Language, Dir, ShowOutsideDays);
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
            Clearable ? () => { Set(null); open.Value = false; } : null,
            () => presets is { Count: > 0 }
                ? Div(
                    Class("flex flex-col sm:flex-row"),
                    Div(
                        Attr("data-slot", "md-date-range-presets"),
                        Class("flex flex-row flex-wrap gap-1 border-b border-m3-outline-variant/60 p-2 sm:w-40 sm:flex-col sm:border-e sm:border-b-0"),
                        Spread(BuildPresets(presets, get, r => { Set(r); open.Value = false; }))),
                    grid.Build("range-calendar", Array.Empty<Content>()))
                : grid.Build("range-calendar", Array.Empty<Content>()),
            Attributes);
    }

    private static Content[] BuildPresets(
        IReadOnlyList<MdDateRangePreset> presets,
        Func<MdDateRange?> current,
        Action<MdDateRange> pick)
    {
        var list = new Content[presets.Count];
        for (var i = 0; i < presets.Count; i++)
        {
            var preset = presets[i];
            list[i] = Button(
                Type("button"),
                Attr("data-slot", "md-date-range-preset"),
                Attr("aria-pressed", () => current() is { } cur && cur.Equals(preset.Range) ? "true" : "false"),
                Attr("class", () =>
                    "cursor-pointer rounded-m3-full px-3 py-1.5 text-start text-xs font-medium transition-colors duration-150 outline-none focus-visible:ring-2 focus-visible:ring-m3-primary " +
                    (current() is { } cur && cur.Equals(preset.Range)
                        ? "bg-m3-secondary-container text-m3-on-secondary-container"
                        : "text-m3-on-surface-variant hover:bg-m3-on-surface/8 hover:text-m3-on-surface")),
                On("click", () => pick(preset.Range)),
                preset.Label);
        }
        return list;
    }
}

/// <summary>
/// Material Design 3 Expressive two-segment date &amp; time picker (Date popover + Time popover side by side
/// under one shared label, status message, inline clear button, and unified <see cref="Value"/> signal).
/// </summary>
public sealed class MdDateTimePicker : Component
{
    public Prop<string> Variant { get; set; } = "outlined";
    public Prop<string?> Label { get; set; }
    public string DatePlaceholder { get; set; } = "Pick a date";
    public string TimePlaceholder { get; set; } = "Select time";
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
    public bool ShowOutsideDays { get; set; } = true;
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
        var variantProp = Variant;
        var labelProp = Label;
        var supportingProp = SupportingText;
        var errorProp = Error;
        var disabledProp = Disabled;
        var fullWidthProp = FullWidth;
        var use24Prop = Use24Hour;
        var stepProp = Step;
        var clearable = Clearable;
        var dateOpen = new Signal<bool>(false);
        var timeOpen = new Signal<bool>(false);
        var options = new CalendarOptions(Min, Max, IsDisabled, Today, Dropdowns, false, Language, Dir, ShowOutsideDays);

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
                dateOpen.Value = false;
            }));

        string? FormatDatePart() => signal.Value is { } dt ? options.Language.DateText(dt.Date) : null;
        string? FormatTimePart() => signal.Value is { } dt
            ? MdTimeField.FormatDisplay(MdTimeField.FormatTime24(dt.Hour, dt.Minute), use24Prop.Value)
            : null;

        var dateTrigger = new P.PopoverTrigger
        {
            ChildContent = new Slot(() => Spread(
                new Icon { Of = Lucide.Calendar, Attributes = [Class("size-5 shrink-0 text-m3-on-surface-variant")] },
                Span(
                    Attr("data-slot", "md-date-time-picker-date"),
                    Attr("class", () => FormatDatePart() is null
                        ? "min-w-0 flex-1 truncate text-base text-m3-on-surface-variant/70"
                        : "min-w-0 flex-1 truncate text-base tabular-nums text-m3-on-surface"),
                    Text(() => FormatDatePart() ?? DatePlaceholder)),
                new Icon { Of = Lucide.ChevronDown, Attributes = [Class("size-4 shrink-0 text-m3-on-surface-variant")] })),
            Attributes =
            [
                Attr("data-slot", "md-date-time-picker"),
                Attr("aria-label", () => (labelProp.Value ?? "Date and time") + " date"),
                Attr("aria-invalid", () => errorProp.Value ? "true" : null),
                Attr("disabled", () => disabledProp.Value ? "" : null),
                Class("flex min-w-0 flex-1 cursor-pointer items-center gap-2 bg-transparent text-start outline-none disabled:cursor-not-allowed"),
                On("keydown", e => { if (e.Key == "ArrowDown" && !disabledProp.Value) dateOpen.Value = true; }),
                .. Attributes,
            ],
        };

        var datePanel = new P.PopoverContent
        {
            Side = "bottom",
            Align = "start",
            SideOffset = 6,
            ChildContent = new Slot(() => grid.Build("calendar", Array.Empty<Content>())),
            Attributes =
            [
                Attr("data-slot", "md-date-time-picker-date-content"),
                Attr("aria-label", () => (labelProp.Value ?? "Date") + " calendar"),
                Class("z-50 w-auto rounded-m3-lg border border-m3-outline-variant bg-m3-surface-container-high text-m3-on-surface shadow-m3-2 outline-none"),
            ],
        };

        var timeTrigger = new P.PopoverTrigger
        {
            ChildContent = new Slot(() => Spread(
                new Icon { Of = Lucide.Clock, Attributes = [Class("size-5 shrink-0 text-m3-on-surface-variant")] },
                Span(
                    Attr("data-slot", "md-date-time-picker-time"),
                    Attr("class", () => FormatTimePart() is null
                        ? "min-w-0 flex-1 truncate text-base text-m3-on-surface-variant/70"
                        : "min-w-0 flex-1 truncate text-base tabular-nums text-m3-on-surface"),
                    Text(() => FormatTimePart() ?? TimePlaceholder)),
                new Icon { Of = Lucide.ChevronDown, Attributes = [Class("size-4 shrink-0 text-m3-on-surface-variant")] })),
            Attributes =
            [
                Attr("data-slot", "md-date-time-picker-time-trigger"),
                Attr("aria-label", () => (labelProp.Value ?? "Date and time") + " time"),
                Attr("aria-invalid", () => errorProp.Value ? "true" : null),
                Attr("disabled", () => disabledProp.Value ? "" : null),
                Class("flex min-w-0 flex-1 cursor-pointer items-center gap-2 bg-transparent text-start outline-none disabled:cursor-not-allowed"),
                On("keydown", e => { if (e.Key == "ArrowDown" && !disabledProp.Value) timeOpen.Value = true; }),
            ],
        };

        var timePanel = new P.PopoverContent
        {
            Side = "bottom",
            Align = "start",
            SideOffset = 6,
            ChildContent = new Slot(() => Div(
                Class("flex flex-col gap-3 p-3"),
                MdTimeField.BuildTimeColumns(
                    CurrentHour,
                    CurrentMinute,
                    (h, m) =>
                    {
                        var baseDate = signal.Peek()?.Date ?? options.Today;
                        Set(new DateTime(baseDate.Year, baseDate.Month, baseDate.Day, h, m, 0));
                    },
                    () => use24Prop.Value,
                    () => MdTimeField.ResolveMinuteStep(stepProp.Value)),
                Div(
                    Class("flex justify-end border-t border-m3-outline-variant/60 pt-2"),
                    Button(
                        Type("button"),
                        Class("cursor-pointer rounded-m3-full bg-m3-primary px-3.5 py-1.5 text-xs font-medium text-m3-on-primary hover:opacity-90"),
                        On("click", () => timeOpen.Value = false),
                        "Done")))),
            Attributes =
            [
                Attr("data-slot", "md-date-time-picker-time-content"),
                Attr("aria-label", () => (labelProp.Value ?? "Time") + " picker"),
                Class("z-50 w-auto rounded-m3-lg border border-m3-outline-variant bg-m3-surface-container-high text-m3-on-surface shadow-m3-2 outline-none"),
            ],
        };

        return Div(
            Attr("data-slot", "md-date-time-picker-root"),
            Attr("class", () => "flex flex-col gap-1.5 " + (fullWidthProp.Value ? "w-full" : "w-96")),
            When(
                () => !string.IsNullOrWhiteSpace(labelProp.Value),
                () => Span(
                    Attr("class", () => "px-1 text-xs font-medium " + (errorProp.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                    Text(() => labelProp.Value ?? ""))),
            Div(
                Class("grid grid-cols-1 gap-2 sm:grid-cols-[1fr_minmax(10rem,auto)]"),
                new P.Popover
                {
                    Open = dateOpen,
                    ChildContent = new Slot(() => Spread(
                        Div(
                            Attr("class", () => MdTextField.ContainerClasses(variantProp.Value, errorProp.Value, disabledProp.Value)),
                            dateTrigger),
                        datePanel)),
                },
                new P.Popover
                {
                    Open = timeOpen,
                    ChildContent = new Slot(() => Spread(
                        Div(
                            Attr("class", () => MdTextField.ContainerClasses(variantProp.Value, errorProp.Value, disabledProp.Value)),
                            timeTrigger,
                            When(
                                () => clearable && !disabledProp.Value && signal.Value is not null,
                                () => MdDatePickerFrame.ClearButton("md-date-time-picker-clear", "Clear date and time", () =>
                                {
                                    Set(null);
                                    dateOpen.Value = false;
                                    timeOpen.Value = false;
                                }))),
                        timePanel)),
                }),
            When(
                () => !string.IsNullOrWhiteSpace(supportingProp.Value),
                () => Span(
                    Attr("class", () => "px-4 text-xs " + (errorProp.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                    Text(() => supportingProp.Value ?? ""))));
    }
}

internal static class MdDatePickerFrame
{
    public static Node ClearButton(string slot, string ariaLabel, Action onClear) => Button(
        Type("button"),
        Attr("data-slot", slot),
        Attr("aria-label", ariaLabel),
        Class("inline-flex size-8 shrink-0 cursor-pointer items-center justify-center rounded-m3-full text-m3-on-surface-variant transition-colors duration-150 hover:bg-m3-on-surface/8 focus-visible:ring-2 focus-visible:ring-m3-primary"),
        On("click", onClear),
        SvgEl("svg",
            Attr("viewBox", "0 0 24 24"),
            Attr("fill", "none"),
            Attr("stroke", "currentColor"),
            Attr("stroke-width", "2"),
            Attr("stroke-linecap", "round"),
            Attr("aria-hidden", "true"),
            Class("size-4"),
            SvgEl("path", Attr("d", "M6 6l12 12M18 6 6 18"))));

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
        Action? onClear,
        Func<Node> panelBody,
        Content[] attributes)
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
                Class("flex min-w-0 flex-1 cursor-pointer items-center gap-2 bg-transparent text-start outline-none disabled:cursor-not-allowed"),
                On("keydown", e => { if (e.Key == "ArrowDown" && !disabled.Value) open.Value = true; }),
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
                ChildContent = new Slot(() => Spread(
                    Div(
                        Attr("class", () => MdTextField.ContainerClasses(variant.Value, error.Value, disabled.Value)),
                        trigger,
                        onClear is not null
                            ? When(() => !disabled.Value && text() is not null, () => ClearButton(slot + "-clear", "Clear", onClear))
                            : Spread()),
                    content)),
            },
            When(
                () => !string.IsNullOrWhiteSpace(supportingText.Value),
                () => Span(
                    Attr("class", () => "px-4 text-xs " + (error.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                    Text(() => supportingText.Value ?? ""))));
    }

    public static Node BuildEditable(
        string slot,
        Prop<string> variant,
        Prop<string?> label,
        string placeholder,
        Prop<string?> supportingText,
        Prop<bool> error,
        Prop<bool> disabled,
        Prop<bool> fullWidth,
        Signal<bool> open,
        Signal<string> draft,
        Signal<bool> typing,
        Action onCommit,
        Action? onClear,
        Func<bool> hasValue,
        Func<Node> panelBody,
        Content[] attributes)
    {
        var calendarTrigger = new P.PopoverTrigger
        {
            ChildContent = new Slot(() => new Icon { Of = Lucide.Calendar, Attributes = [Class("size-5")] }),
            Attributes =
            [
                Attr("data-slot", slot + "-trigger"),
                Attr("aria-label", () => "Open " + (label.Value ?? "date") + " calendar"),
                Attr("disabled", () => disabled.Value ? "" : null),
                Class("inline-flex size-8 shrink-0 cursor-pointer items-center justify-center rounded-m3-full text-m3-on-surface-variant transition-colors duration-150 hover:bg-m3-on-surface/8 focus-visible:ring-2 focus-visible:ring-m3-primary disabled:cursor-not-allowed"),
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
                ChildContent = new Slot(() => Spread(
                    Div(
                        Attr("class", () => MdTextField.ContainerClasses(variant.Value, error.Value, disabled.Value)),
                        El("label",
                            Class("flex min-w-0 flex-1 flex-col gap-0.5"),
                            When(
                                () => !string.IsNullOrWhiteSpace(label.Value),
                                () => Span(
                                    Attr("class", () => "text-xs font-medium " + (error.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                                    Text(() => label.Value ?? ""))),
                            El("input",
                                Type("text"),
                                Attr("data-slot", slot),
                                Attr("placeholder", placeholder),
                                Attr("value", () => draft.Value),
                                Attr("aria-invalid", () => error.Value ? "true" : null),
                                Attr("disabled", () => disabled.Value ? "" : null),
                                Class("w-full bg-transparent text-base tabular-nums text-m3-on-surface placeholder:text-m3-on-surface-variant/70 outline-none disabled:cursor-not-allowed"),
                                On("focus", () => typing.Value = true),
                                OnInput(e => { typing.Value = true; draft.Value = e.Value ?? ""; }),
                                On("blur", onCommit),
                                On("keydown", e =>
                                {
                                    if (e.Key == "Enter") onCommit();
                                    else if (e.Key == "ArrowDown" && !disabled.Value) open.Value = true;
                                }),
                                Splat(attributes))),
                        onClear is not null
                            ? When(() => !disabled.Value && hasValue(), () => ClearButton(slot + "-clear", "Clear", onClear))
                            : Spread(),
                        calendarTrigger),
                    content)),
            },
            When(
                () => !string.IsNullOrWhiteSpace(supportingText.Value),
                () => Span(
                    Attr("class", () => "px-4 text-xs " + (error.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                    Text(() => supportingText.Value ?? ""))));
    }
}
