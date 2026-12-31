# MdCalendar

> Material Design 3 Expressive calendar and range calendar with full keyboard navigation, month/year dropdowns, week numbers, and RTL support.

## Install

```bash
dotnet nwui add @m3e/mdcalendar
```

- **Registry ID:** `mdcalendar`
- **Live Demo:** https://systemad.github.io/material-expressive/mdcalendar
- **Files:** `MdCalendar.cs`, `MdCalendarClock.cs`, `MdCalendarGrid.cs`, `MdCalendarLanguage.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Icons`

## Examples

### Single-day M3E calendar with month/year dropdowns

```nwui
new MdCalendar
{
    Value = selectedDay,
    Dropdowns = true,
}
```

### Date range calendar with week numbers

```nwui
new MdRangeCalendar
{
    Value = selectedRange,
    ShowWeekNumbers = true,
}
```

## API Reference

### MdCalendar & MdRangeCalendar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<DateTime?>? / Signal<MdDateRange?>?` | `null` | Controlled selected date or range. |
| `DefaultValue` | `DateTime? / MdDateRange?` | `null` | Initial value when uncontrolled. |
| `OnValueChange` | `Action<DateTime>? / Action<MdDateRange>?` | `null` | Callback when user selects a date or completes a range. |
| `Min / Max` | `Prop<DateTime?>` | `null` | Earliest and latest selectable dates. |
| `IsDisabled` | `Func<DateTime, bool>?` | `null` | Predicate disabling specific dates (e.g. weekends). |
| `Dropdowns` | `bool` | `false` | Renders month and year select dropdowns in the header. |
| `ShowWeekNumbers` | `bool` | `false` | Displays ISO week numbers along the leading edge with a W header. |
| `ShowOutsideDays` | `bool` | `true` | Shows dimmed days from adjacent months (set false to hide them). |
| `Language` | `MdCalendarLanguage?` | `Default` | Localized month/weekday names, FirstDayOfWeek, WeekShort, and date formatting. |

