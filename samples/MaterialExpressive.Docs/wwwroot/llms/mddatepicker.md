# MdDatePicker

> Material Design 3 Expressive Date, Date Range, and DateTime pickers powered by NwUi.Primitives.Popover, MdCalendar, and MdTimeField.

## Install

```bash
dotnet nwui add @m3e/mddatepicker
```

- **Registry ID:** `mddatepicker`
- **Live Demo:** https://systemad.github.io/material-expressive/mddatepicker
- **Files:** `MdDatePicker.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`, `NwUi.Icons`
- **Registry Dependencies:** `mdcalendar`, `mdtextfield`, `mdtimefield`

## Examples

### Date, Date Range with presets & two-segment DateTime picker

```nwui
// Single date with inline clear
new MdDatePicker { Label = "Release date", Value = singleDate, Clearable = true, Dropdowns = true }

// Date range with quick presets sidebar
new MdDateRangePicker { Label = "Sprint window", Value = dateRange, Presets = DemoPresets, Clearable = true }

// Two-segment Date + Time
new MdDateTimePicker { Label = "Deployment window", Value = dateTime, Step = 900, Clearable = true }
```

### Editable (typeable) date input & display format presets

```nwui
new MdDatePicker { Label = "Type or pick", Editable = true, Clearable = true, Value = editableDate }
new MdDatePicker { Label = "ISO 8601 format", Format = "iso", DefaultValue = new DateTime(2026, 6, 15) }
new MdDatePicker { Label = "Weekday format", Format = "weekday", DefaultValue = new DateTime(2026, 6, 15) }
```

## API Reference

### MdDatePicker, MdDateRangePicker & MdDateTimePicker Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<DateTime?>? / Signal<MdDateRange?>?` | `null` | Controlled date, date range, or date+time signal. |
| `Field` | `Field<DateTime?>? / Field<MdDateRange?>?` | `null` | Optional NetWasm.UI.Forms field binding. |
| `Variant` | `string` | `outlined` | Trigger field style: outlined or filled. |
| `Format` | `string` | `short` | MdDatePicker display preset: short, long, weekday, or iso. |
| `FormatDate` | `Func<DateTime, string>?` | `null` | Custom formatter overriding Format. |
| `Editable` | `bool` | `false` | MdDatePicker: enables direct text typing alongside the calendar button. |
| `Presets` | `IReadOnlyList<MdDateRangePreset>?` | `null` | MdDateRangePicker: quick-select preset sidebar beside the calendar. |
| `Clearable` | `bool` | `false` | Shows an inline × clear button directly on the field when a value is set. |
| `Dropdowns` | `bool` | `false` | Shows month and year select dropdowns in the calendar. |
| `Use24Hour` | `bool` | `true` | MdDateTimePicker: 24-hour (default) or 12-hour AM/PM clock. |
| `Step` | `int?` | `300` | MdDateTimePicker: minute granularity in seconds (e.g. 900 = 15 min). |
| `ShowOutsideDays` | `bool` | `true` | Shows dimmed adjacent-month days (set false to hide). |

