# MdIconButton

> Material Design 3 Expressive icon button with standard, filled, tonal, and outlined variants plus toggle shape morphing.

## Install

```bash
dotnet nwui add @m3e/mdiconbutton
```

- **Registry ID:** `mdiconbutton`
- **Live Demo:** https://systemad.github.io/material-expressive/mdiconbutton
- **Files:** `MdIconButton.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Variants & toggle morph

```nwui
<MdIconButton Variant="filled" Toggle="@(true)" Selected="@liked" aria-label="Like">
    <Icon Of="@Lucide.Heart" />
</MdIconButton>
```

### Expressive sizes (xs, sm, md, lg, xl)

```nwui
<MdIconButton Variant="tonal" Size="xs" aria-label="XS"><Icon Of="@Lucide.Sparkles" /></MdIconButton>
<MdIconButton Variant="tonal" Size="md" aria-label="MD"><Icon Of="@Lucide.Sparkles" /></MdIconButton>
<MdIconButton Variant="tonal" Size="xl" aria-label="XL"><Icon Of="@Lucide.Sparkles" /></MdIconButton>
```

## API Reference

### MdIconButton Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"standard"` | Style: standard, filled, tonal, or outlined. |
| `Size` | `string` | `"sm"` | M3E size: xs, sm, md, lg, or xl. |
| `Toggle` | `bool` | `false` | Enables stateful toggle pill-to-square morphing. |
| `Selected` | `Signal<bool>?` | `null` | Controlled toggle state. |
| `DefaultSelected` | `bool` | `false` | Initial toggle state when uncontrolled. |
| `Disabled` | `bool` | `false` | Disables interaction. |
| `OnClick` | `Action?` | `null` | Click callback. |

