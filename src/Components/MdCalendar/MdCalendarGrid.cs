// Adapted from NetWasm.UI.Kit (MIT License, https://github.com/matengo/NetWasm.UI.Kit) for Material Design 3 Expressive.
using System;
using System.Collections.Generic;
using NetWasm.UI;
using NetWasm.UI.Dom;
using NetWasm.UI.Reactive;
using NwUi.Icons;
using static NetWasm.UI.Html;

namespace MaterialExpressive;

/// <summary>The settings the calendars and the date pickers share.</summary>
internal sealed class CalendarOptions(
    Prop<DateTime?> min,
    Prop<DateTime?> max,
    Func<DateTime, bool>? isDisabled,
    DateTime? today,
    bool dropdowns,
    bool showWeekNumbers,
    MdCalendarLanguage? language,
    Prop<string?> dir,
    bool showOutsideDays = true)
{
    public DateTime Today { get; } = (today ?? MdCalendarClock.Today()).Date;

    public bool Dropdowns => dropdowns;

    public bool ShowWeekNumbers => showWeekNumbers;

    public bool ShowOutsideDays => showOutsideDays;

    public MdCalendarLanguage Language { get; } = language ?? MdCalendarLanguage.Default;

    public bool IsRtl => dir.Value == "rtl";

    /// <summary>The first day the calendar can show as the current one. A calendar with lists stops where they do.</summary>
    public DateTime First => min.Value?.Date ?? new DateTime(dropdowns ? Today.Year - 100 : 1000, 1, 1);

    public DateTime Last => max.Value?.Date ?? new DateTime(dropdowns ? Today.Year + 10 : 9000, 12, 31);

    public DateTime Clamp(DateTime day) => day < First ? First : day > Last ? Last : day;

    public bool CanPick(DateTime day) =>
        !(day < min.Value?.Date) && !(day > max.Value?.Date) && !(isDisabled?.Invoke(day) ?? false);
}

/// <summary>How a day looks.</summary>
internal enum CalendarMark
{
    None,
    Selected,
    Start,
    Middle,
    End,
}

/// <summary>What is picked, and what a pick does.</summary>
internal abstract class CalendarSelection
{
    /// <summary>The day to show when the value changes; null when nothing is picked.</summary>
    public abstract DateTime? Anchor { get; }

    public abstract CalendarMark Mark(DateTime day);

    public abstract void Pick(DateTime day);

    /// <summary>The pointer or the keyboard is on the day.</summary>
    public virtual void Preview(DateTime day)
    {
    }
}

internal sealed class CalendarSingle(Func<DateTime?> value, Action<DateTime> pick) : CalendarSelection
{
    public override DateTime? Anchor => value()?.Date;

    public override CalendarMark Mark(DateTime day) => value()?.Date == day ? CalendarMark.Selected : CalendarMark.None;

    public override void Pick(DateTime day) => pick(day);
}

internal sealed class CalendarPeriod(Func<MdDateRange?> value, Action<MdDateRange> pick) : CalendarSelection
{
    private readonly Signal<DateTime?> start = new(null);
    private readonly Signal<DateTime?> preview = new(null);

    public override DateTime? Anchor => value()?.From;

    public override CalendarMark Mark(DateTime day)
    {
        var range = start.Value is { } from ? new MdDateRange(from, preview.Value ?? from) : value();
        if (range is not { } shown || !shown.Contains(day))
        {
            return CalendarMark.None;
        }

        return shown.From == shown.To ? CalendarMark.Selected
            : day == shown.From ? CalendarMark.Start
            : day == shown.To ? CalendarMark.End
            : CalendarMark.Middle;
    }

    public override void Pick(DateTime day)
    {
        if (start.Peek() is not { } from)
        {
            preview.Value = day;
            start.Value = day;
            return;
        }

        pick(new MdDateRange(from, day));
        start.Value = null;
    }

    public override void Preview(DateTime day)
    {
        if (start.Peek() is not null)
        {
            preview.Value = day;
        }
    }

    /// <summary>Forgets a first click that got no second one.</summary>
    public void Cancel() => start.Value = null;
}

/// <summary>The month that every calendar and date picker shows. The rows and cells stay; what they show changes.</summary>
internal sealed class CalendarGrid
{
    private const int Rows = 6;

    private readonly CalendarOptions options;
    private readonly CalendarSelection selection;
    private readonly Element?[] days = new Element?[Rows * 7];

    /// <summary>The day that Tab goes to. The calendar shows its month.</summary>
    private readonly Signal<DateTime> current;

    private readonly Computed<DateTime> firstCell;

    public CalendarGrid(CalendarOptions options, CalendarSelection selection)
    {
        this.options = options;
        this.selection = selection;
        current = new Signal<DateTime>(options.Clamp(selection.Anchor ?? options.Today));
        firstCell = new Computed<DateTime>(() =>
        {
            var first = new DateTime(current.Value.Year, current.Value.Month, 1);
            return first.AddDays(-(((int)first.DayOfWeek - (int)options.Language.FirstDayOfWeek + 7) % 7));
        });
        _ = new Effect(() =>
        {
            if (selection.Anchor is { } anchor)
            {
                current.Value = options.Clamp(anchor);
            }
        });
    }

    public void Focus()
    {
        var index = (current.Peek() - firstCell.Peek()).Days;
        if (index >= 0 && index < days.Length)
        {
            days[index]?.Focus();
        }
    }

    public Element Build(string slot, Content[] attributes)
    {
        var language = options.Language;
        var captionId = UseId("calendar-caption");
        var rows = new Content[Rows];
        for (var row = 0; row < Rows; row++)
        {
            rows[row] = Week(row);
        }

        return Div(
            Attr("data-slot", "md-" + slot),
            Splat(attributes, "w-fit px-2.5 pt-2.5 pb-2 text-sm"),
            Div(
                Class("mb-1.5 flex items-center justify-between gap-1"),
                Step(-1, language.PreviousMonth, Lucide.ChevronLeft),
                // The lists don't say the month and the year together, so the heading is still there to name the grid.
                Div(
                    Id(captionId),
                    Attr("data-slot", "calendar-caption"),
                    Attr("aria-live", "polite"),
                    Class(options.Dropdowns ? "sr-only" : "font-medium"),
                    Text(() => language.MonthFormat(language, current.Value))),
                options.Dropdowns ? Lists() : Spread(),
                Step(1, language.NextMonth, Lucide.ChevronRight)),
            Html.Table(
                Attr("role", "grid"),
                Attr("aria-labelledby", captionId),
                Class("w-full border-collapse"),
                On(
                    "keydown",
                    OnKey,
                    ListenerFlags.PreventDefaultKeys,
                    "ArrowLeft ArrowRight ArrowUp ArrowDown Home End PageUp PageDown"),
                Thead(Weekdays()),
                Tbody(rows)));
    }

    private Element Step(int months, string label, IconData icon)
    {
        // aria-disabled, not disabled: a button that is disabled while it has focus loses it.
        Func<bool> isAtEnd = () =>
        {
            var month = new DateTime(current.Value.Year, current.Value.Month, 1);
            return months < 0 ? month <= options.First : month.AddMonths(1) > options.Last;
        };
        return Html.Button(
            Type("button"),
            Attr("aria-label", label),
            Attr("aria-disabled", () => isAtEnd() ? "true" : null),
            Class(
                "inline-flex size-9 shrink-0 cursor-pointer items-center justify-center rounded-m3-full outline-none transition-colors hover:bg-m3-on-surface/8 hover:text-m3-on-surface " +
                "focus-visible:ring-2 focus-visible:ring-m3-primary aria-disabled:pointer-events-none aria-disabled:opacity-50"),
            OnClick(() => MoveMonths(months)),
            new Icon { Of = icon, Attributes = [Class("size-4 rtl:rotate-180")] });
    }

    private Element Lists()
    {
        var language = options.Language;
        var months = new List<Content>();
        for (var i = 1; i <= 12; i++)
        {
            var month = i;
            months.Add(Html.Option(
                Attr("value", month.ToString()),
                NetWasm.UI.Attr.BoolProperty("selected", () => current.Value.Month == month),
                language.Months[month - 1]));
        }

        var years = new List<Content>();
        for (var i = options.First.Year; i <= options.Last.Year; i++)
        {
            var year = i;
            years.Add(Html.Option(
                Attr("value", year.ToString()),
                NetWasm.UI.Attr.BoolProperty("selected", () => current.Value.Year == year),
                year.ToString()));
        }

        return Div(
            Class("flex items-center gap-1"),
            List(language.Month, months, month => month - current.Peek().Month),
            List(language.Year, years, year => (year - current.Peek().Year) * 12));
    }

    private Element List(string label, List<Content> items, Func<int, int> monthsTo) => Div(
        Class("relative inline-flex items-center"),
        Html.Select(
            Attr("aria-label", label),
            Class(
                "h-8 cursor-pointer appearance-none rounded-m3-sm border border-m3-outline-variant bg-m3-surface-container-high ps-2.5 pe-6 text-xs font-medium text-m3-on-surface outline-none transition-colors [field-sizing:content] hover:bg-m3-surface-container-highest " +
                "focus-visible:border-m3-primary focus-visible:ring-2 focus-visible:ring-m3-primary"),
            OnChange(e =>
            {
                if (int.TryParse(e.Value, out var picked))
                {
                    MoveMonths(monthsTo(picked));
                }
            }),
            Spread(items.ToArray())),
        new Icon
        {
            Of = Lucide.ChevronDown,
            Attributes = [Class("pointer-events-none absolute end-1.5 size-3.5 text-m3-on-surface-variant")],
        });

    private Element Weekdays()
    {
        var language = options.Language;
        var cells = new List<Content>();
        if (options.ShowWeekNumbers)
        {
            cells.Add(Th(
                Attr("scope", "col"),
                Attr("aria-label", language.Week),
                Class("size-8 text-xs font-medium text-m3-on-surface-variant/70"),
                language.WeekShort));
        }

        for (var i = 0; i < 7; i++)
        {
            var name = language.Weekdays[((int)language.FirstDayOfWeek + i) % 7];
            cells.Add(Th(
                Attr("scope", "col"),
                Attr("aria-label", name),
                Class("h-8 w-9 text-xs font-normal text-m3-on-surface-variant"),
                MdCalendarLanguage.Short(name, 2)));
        }

        return Tr(cells.ToArray());
    }

    private Element Week(int row)
    {
        var cells = new List<Content>();
        if (options.ShowWeekNumbers)
        {
            cells.Add(Th(
                Attr("scope", "row"),
                Class("size-8 text-xs font-normal text-m3-on-surface-variant tabular-nums"),
                Text(() => WeekNumber(firstCell.Value.AddDays(row * 7)).ToString())));
        }

        for (var column = 0; column < 7; column++)
        {
            cells.Add(Cell((row * 7) + column));
        }

        return Tr(cells.ToArray());
    }

    private Element Cell(int index)
    {
        var column = index % 7;
        var date = new Computed<DateTime>(() => firstCell.Value.AddDays(index));
        var mark = new Computed<CalendarMark>(() => selection.Mark(date.Value));
        var canPick = new Computed<bool>(() => options.CanPick(date.Value));
        var button = Html.Button(
            Type("button"),
            Attr("data-slot", "calendar-day"),
            Attr("aria-label", () => options.Language.DayFormat(options.Language, date.Value)),
            Attr("aria-current", () => date.Value == options.Today ? "date" : null),
            Attr("aria-disabled", () => canPick.Value ? null : "true"),
            Attr("tabindex", () => date.Value == current.Value ? "0" : "-1"),
            OnClick(() =>
            {
                var day = date.Peek();
                if (canPick.Peek())
                {
                    current.Value = day;
                    selection.Pick(day);
                    // A day of another month moves to another cell when that month is shown.
                    Focus();
                }
            }),
            On("mouseover", () => selection.Preview(date.Peek())),
            Class(() => DayClasses(mark.Value, canPick.Value, date.Value.Month != current.Value.Month, date.Value == options.Today, options.ShowOutsideDays)),
            Text(() => date.Value.Day.ToString()));
        days[index] = button;
        return Td(
            Attr("role", "gridcell"),
            Attr("aria-selected", () => mark.Value == CalendarMark.None ? "false" : "true"),
            Attr("data-range", () => mark.Value switch
            {
                CalendarMark.Start => "start",
                CalendarMark.Middle => "middle",
                CalendarMark.End => "end",
                _ => null,
            }),
            Class("p-0 py-0.5 text-center"),
            Div(
                Class(() =>
                {
                    var isOutside = date.Value.Month != current.Value.Month;
                    if (isOutside && !options.ShowOutsideDays)
                    {
                        return null;
                    }

                    var band = isOutside ? "bg-m3-primary-container/25" : "bg-m3-primary-container/60";
                    var beforeBand = isOutside ? "before:bg-m3-primary-container/25" : "before:bg-m3-primary-container/60";
                    return mark.Value switch
                    {
                        CalendarMark.Start when column < 6 => "relative before:pointer-events-none before:absolute before:inset-y-0 before:end-0 before:w-1/2 " + beforeBand,
                        CalendarMark.Middle => band + (column == 0 ? " rounded-s-m3-full" : "") + (column == 6 ? " rounded-e-m3-full" : ""),
                        CalendarMark.End when column > 0 => "relative before:pointer-events-none before:absolute before:inset-y-0 before:start-0 before:w-1/2 " + beforeBand,
                        _ => null,
                    };
                }),
                button));
    }

    private static string DayClasses(CalendarMark mark, bool canPick, bool isOutside, bool isToday, bool showOutsideDays)
    {
        if (isOutside && !showOutsideDays)
        {
            return "invisible pointer-events-none size-9";
        }

        const string Base =
            "relative z-10 inline-flex size-9 items-center justify-center rounded-m3-full border border-transparent tabular-nums outline-none transition-colors " +
            "focus-visible:z-20 focus-visible:border-m3-primary focus-visible:ring-2 focus-visible:ring-m3-primary ";
        var look = mark switch
        {
            CalendarMark.None when !canPick => "text-m3-on-surface-variant/35 line-through cursor-not-allowed",
            CalendarMark.None when isOutside => "text-m3-on-surface-variant/35 hover:bg-m3-on-surface/8 hover:text-m3-on-surface",
            CalendarMark.None => "text-m3-on-surface hover:bg-m3-on-surface/8",
            CalendarMark.Middle when isOutside => "text-m3-on-surface-variant/50",
            CalendarMark.Middle => "text-m3-on-primary-container",
            _ when isOutside => "bg-m3-primary/35 text-m3-on-surface/75 hover:bg-m3-primary/50",
            _ => "bg-m3-primary text-m3-on-primary hover:opacity-90",
        };
        return Base + look + (isToday && mark is CalendarMark.None or CalendarMark.Middle ? " border-m3-primary! font-semibold text-m3-primary" : (isToday ? " font-semibold" : ""));
    }

    private void OnKey(DomEvent e)
    {
        var day = current.Peek();
        var intoWeek = ((int)day.DayOfWeek - (int)options.Language.FirstDayOfWeek + 7) % 7;
        var forward = options.IsRtl ? -1 : 1;
        DateTime? next = e.Key switch
        {
            "ArrowLeft" => day.AddDays(-forward),
            "ArrowRight" => day.AddDays(forward),
            "ArrowUp" => day.AddDays(-7),
            "ArrowDown" => day.AddDays(7),
            "Home" => day.AddDays(-intoWeek),
            "End" => day.AddDays(6 - intoWeek),
            "PageUp" => day.AddMonths(e.Shift ? -12 : -1),
            "PageDown" => day.AddMonths(e.Shift ? 12 : 1),
            _ => null,
        };
        if (next is { } to)
        {
            current.Value = options.Clamp(to);
            selection.Preview(current.Peek());
            Focus();
        }
    }

    private void MoveMonths(int months) => current.Value = options.Clamp(current.Peek().AddMonths(months));

    /// <summary>The ISO 8601 week, which is the one its Thursday is in.</summary>
    private static int WeekNumber(DateTime day)
    {
        while (day.DayOfWeek != DayOfWeek.Thursday)
        {
            day = day.AddDays(1);
        }

        return ((day.DayOfYear - 1) / 7) + 1;
    }
}
