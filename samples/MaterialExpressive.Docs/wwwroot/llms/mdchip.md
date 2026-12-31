# MdChip

> Material Design 3 assist, filter, input, and suggestion chip with selection checkmark, elevated variant, and dismiss action.

## Install

```bash
dotnet nwui add @m3e/mdchip
```

- **Registry ID:** `mdchip`
- **Live Demo:** https://systemad.github.io/material-expressive/mdchip
- **Files:** `MdChip.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Assist, filter, input & elevated chips

```nwui
<MdChip Variant="assist"><Icon Of="@Lucide.Calendar" /><span>Add to calendar</span></MdChip>
<MdChip Variant="filter" Selected="@wifi">Wi-Fi</MdChip>
<MdChip Variant="input" Dismissible="@(true)"><Icon Of="@Lucide.User" /><span>Alex</span></MdChip>
<MdChip Variant="suggestion" Elevated="@(true)"><Icon Of="@Lucide.Compass" /><span>Nearby</span></MdChip>
```

### Filter chip group

```nwui
<MdChip Variant="filter" DefaultSelected="@(true)">Components</MdChip>
<MdChip Variant="filter" DefaultSelected="@(false)">Motion</MdChip>
```

## API Reference

### MdChip Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"assist"` | Chip type: assist, filter, input, or suggestion. |
| `Elevated` | `bool` | `false` | Uses surface-container-low and level-1 shadow. |
| `Selected` | `Signal<bool>?` | `null` | Controlled selection state for filter chips. |
| `DefaultSelected` | `bool` | `false` | Initial selection state when uncontrolled. |
| `Dismissible` | `bool` | `false` | Shows trailing close button for input chips. |
| `Disabled` | `bool` | `false` | Disables chip interaction. |
| `OnClick` | `Action?` | `null` | Click callback. |
| `OnDismiss` | `Action?` | `null` | Dismiss callback when close button is clicked. |

