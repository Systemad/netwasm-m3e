# MdSwitch

> Material Design 3 Expressive binary switch with 52x32 track, spring-animated 16dp/24dp/28dp handle, and optional selection icons.

## Install

```bash
dotnet nwui add @m3e/mdswitch
```

- **Registry ID:** `mdswitch`
- **Live Demo:** https://systemad.github.io/material-expressive/mdswitch
- **Files:** `MdSwitch.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Built-in icon configurations

```nwui
<MdSwitch Checked="@enabled" aria-label="Dynamic color" />
<MdSwitch Icons="both" DefaultChecked="@(false)" aria-label="Springs" />
<MdSwitch Icons="none" DefaultChecked="@(false)" aria-label="Minimal" />
```

### Custom thumb icons

```nwui
<MdSwitch Checked="@darkPreview" aria-label="Appearance">
    <template slot="CheckedIcon"><Icon Of="@Lucide.Moon" /></template>
    <template slot="UncheckedIcon"><Icon Of="@Lucide.Sun" /></template>
</MdSwitch>
```

## API Reference

### MdSwitch Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Checked` | `Signal<bool>?` | `null` | Controlled checked signal. |
| `DefaultChecked` | `bool` | `false` | Initial checked state when uncontrolled. |
| `Icons` | `string` | `"selected"` | Built-in icon mode: none, selected, or both. |
| `CheckedIcon` | `Slot?` | `null` | Custom icon rendered inside the thumb when checked. |
| `UncheckedIcon` | `Slot?` | `null` | Custom icon rendered inside the thumb when unchecked. |
| `Disabled` | `bool` | `false` | Disables interaction. |
| `OnCheckedChange` | `Action<bool>?` | `null` | Callback when toggled. |

