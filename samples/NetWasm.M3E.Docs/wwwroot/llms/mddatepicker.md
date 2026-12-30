# MdDatePicker

> Material Design 3 Expressive Date, Date Range, and DateTime pickers powered by NwUi.Primitives.Popover, MdCalendar, and MdTimeField.

## Install

```bash
dotnet nwui add @m3e/mddatepicker
```

- **Registry ID:** `mddatepicker`
- **Live Demo:** https://systemad.github.io/netwasm-m3e/mddatepicker
- **Files:** `MdDatePicker.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`, `NwUi.Icons`
- **Registry Dependencies:** `mdcalendar`, `mdtextfield`, `mdtimefield`

## Examples

### Date, Date Range & DateTime pickers (M3E Popover)

```nwui
// Single date
new MdDatePicker { Label = "Release date", Value = singleDate, Clearable = true, Dropdowns = true }

// Date range
new MdDateRangePicker { Label = "Sprint window", Value = dateRange, Clearable = true }

// Date + Time
new MdDateTimePicker { Label = "Deployment window", Value = dateTime, Step = 900, Clearable = true }
```

### Filled variant, dropdowns & validation states

```nwui
new MdDatePicker { Variant = "filled", Label = "Date of birth", Dropdowns = true }
new MdDatePicker { Label = "Invoice due date", Error = true, SupportingText = "Due date is required" }
```

## API Reference

### MdDatePicker, MdDateRangePicker & MdDateTimePicker Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<DateTime?>? / Signal<MdDateRange?>?` | `null` | Controlled date, date range, or date+time signal. |
| `Field` | `Field<DateTime?>? / Field<MdDateRange?>?` | `null` | Optional NetWasm.UI.Forms field binding. |
| `Variant` | `string` | `outlined` | Trigger field style: outlined or filled. |
| `Label` | `string?` | `null` | Visible field label inside the trigger. |
| `Placeholder` | `string` | `"Pick a date"` | Placeholder text when no value is selected. |
| `Clearable` | `bool` | `false` | Shows a Clear action inside the popover. |
| `Dropdowns` | `bool` | `false` | Shows month and year select dropdowns in the calendar. |
| `Use24Hour` | `bool` | `true` | MdDateTimePicker: 24-hour (default) or 12-hour AM/PM clock. |
| `Step` | `int?` | `300` | MdDateTimePicker: minute granularity in seconds (e.g. 900 = 15 min). |
| `Min / Max` | `Prop<DateTime?>` | `null` | Earliest and latest selectable dates. |

