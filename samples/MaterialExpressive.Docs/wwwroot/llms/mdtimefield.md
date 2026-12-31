# MdTimeField

> Material Design 3 Expressive time field powered by NwUi.Primitives.Popover with scrollable hour/minute selector and 12h/24h support.

## Install

```bash
dotnet nwui add @m3e/mdtimefield
```

- **Registry ID:** `mdtimefield`
- **Live Demo:** https://systemad.github.io/material-expressive/mdtimefield
- **Files:** `MdTimeField.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdtextfield`

## Examples

### M3E Popover time pickers (24-hour & 12-hour AM/PM)

```nwui
<MdTimeField Label="Standup time (24h)"
             Value="@standup"
             Min="08:00"
             Max="18:00"
             Step="@(900)"
             Clearable="@(true)" />

<MdTimeField Variant="filled"
             Label="Reminder (12h AM/PM)"
             DefaultValue="14:30"
             Use24Hour="@(false)" />
```

### Error & disabled states

```nwui
<MdTimeField Label="Deadline" DefaultValue="23:30" Error="@(true)" SupportingText="Must be before 22:00" />
<MdTimeField Label="Locked schedule" DefaultValue="09:00" Disabled="@(true)" />
```

## API Reference

### MdTimeField Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<string>?` | `null` | Controlled normalized time string ("HH:mm"). |
| `Field` | `Field<string>?` | `null` | Optional NetWasm.UI.Forms string field binding. |
| `DefaultValue` | `string` | `""` | Initial time value when uncontrolled. |
| `OnValueChange` | `Action<string>?` | `null` | Callback invoked when the selected time changes. |
| `Use24Hour` | `bool` | `true` | 24-hour clock when true, or 12-hour clock with AM/PM when false. |
| `Min / Max` | `string?` | `null` | Minimum and maximum selectable time in "HH:mm" format. |
| `Step` | `int?` | `300` | Minute granularity in seconds (e.g. 900 for 15 minutes). |
| `Variant` | `string` | `outlined` | Trigger field style: outlined or filled. |
| `ShowClockIcon` | `bool` | `true` | Displays a leading clock icon inside the trigger. |
| `Clearable` | `bool` | `false` | Shows a Clear action inside the popover. |

