# MdToolbar

> Material Design 3 Expressive floating and docked toolbar with standard and vibrant tonal surfaces.

## Install

```bash
dotnet nwui add @m3e/mdtoolbar
```

- **Registry ID:** `mdtoolbar`
- **Live Demo:** https://systemad.github.io/material-expressive/mdtoolbar
- **Files:** `MdToolbar.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Floating standard & vibrant

```nwui
<MdToolbar Variant="standard" Layout="floating">
    <MdIconButton Variant="standard" aria-label="Bold"><Icon Of="@Lucide.Bold" /></MdIconButton>
    <MdIconButton Variant="filled" aria-label="Save"><Icon Of="@Lucide.Check" /></MdIconButton>
</MdToolbar>
```

### Docked & vertical

```nwui
<MdToolbar Variant="standard" Layout="docked">...</MdToolbar>
<MdToolbar Variant="standard" Layout="floating" Orientation="vertical">...</MdToolbar>
```

## API Reference

### MdToolbar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"standard"` | Color tone: standard (surface-container) or vibrant (primary-container). |
| `Layout` | `string` | `"floating"` | Layout style: floating (pill with elevation 3) or docked (full-width bar). |
| `Orientation` | `string` | `"horizontal"` | Axis for floating toolbars: horizontal or vertical. |
| `Label` | `string` | `"Toolbar"` | Accessible toolbar aria-label. |
| `ChildContent` | `Slot?` | `null` | Action buttons and controls. |

