# MdCheckbox

> Material Design 3 checkbox supporting checked, unchecked, indeterminate, and error states with 40dp state layer.

## Install

```bash
dotnet nwui add @m3e/mdcheckbox
```

- **Registry ID:** `mdcheckbox`
- **Live Demo:** https://systemad.github.io/material-expressive/mdcheckbox
- **Files:** `MdCheckbox.cs`
- **NuGet Dependencies:** `NwUi`

## Examples

### Checked, unchecked, indeterminate, error & disabled

```nwui
<MdCheckbox Checked="@checked1" aria-label="Accept terms" />
<MdCheckbox Indeterminate="@(true)" aria-label="Select all" />
<MdCheckbox Error="@(true)" DefaultChecked="@(true)" aria-label="Error" />
```

### Labeled preference checklist

```nwui
<label class="inline-flex items-center gap-3 text-sm">
    <MdCheckbox Checked="@opt1" aria-label="Dynamic OKLCH tokens" />
    <span>Dynamic OKLCH tokens</span>
</label>
```

## API Reference

### MdCheckbox Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Checked` | `Signal<bool>?` | `null` | Controlled checked signal. |
| `DefaultChecked` | `bool` | `false` | Initial checked state when uncontrolled. |
| `Indeterminate` | `bool` | `false` | Renders mixed/indeterminate dash state. |
| `Error` | `bool` | `false` | Applies M3 error container/outline styling. |
| `Disabled` | `bool` | `false` | Disables interaction. |
| `OnCheckedChange` | `Action<bool>?` | `null` | Callback when checked state toggles. |

