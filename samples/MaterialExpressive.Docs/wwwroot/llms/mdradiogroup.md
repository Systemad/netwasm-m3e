# MdRadioGroup

> Material Design 3 radio group and radio items with spring-scaled inner dot and 40dp state layer.

## Install

```bash
dotnet nwui add @m3e/mdradiogroup
```

- **Registry ID:** `mdradiogroup`
- **Live Demo:** https://systemad.github.io/material-expressive/mdradiogroup
- **Files:** `MdRadio.nwui`, `MdRadioGroup.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Vertical selection

```nwui
<MdRadioGroup Value="@choice" aria-label="Motion preference">
    <MdRadio Value="expressive">Expressive</MdRadio>
    <MdRadio Value="standard">Standard</MdRadio>
</MdRadioGroup>
```

### Horizontal selection

```nwui
<MdRadioGroup Orientation="horizontal" DefaultValue="medium" aria-label="Contrast level">
    <MdRadio Value="standard">Standard</MdRadio>
    <MdRadio Value="medium">Medium</MdRadio>
    <MdRadio Value="high">High</MdRadio>
</MdRadioGroup>
```

## API Reference

### MdRadioGroup & MdRadio Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<string?>?` | `null` | Controlled selected radio value. |
| `DefaultValue` | `string?` | `null` | Initial selected value when uncontrolled. |
| `Orientation` | `string` | `"vertical"` | Group layout: vertical or horizontal. |
| `Disabled` | `bool` | `false` | Disables the group or an individual MdRadio. |
| `OnValueChange` | `Action<string?>?` | `null` | Callback when selection changes. |

