# MdDivider

> Material Design 3 horizontal, vertical, and inset divider styled with outline-variant.

## Install

```bash
dotnet nwui add @m3e/mddivider
```

- **Registry ID:** `mddivider`
- **Live Demo:** https://systemad.github.io/material-expressive/mddivider
- **Files:** `MdDivider.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Horizontal, inset & vertical

```nwui
<MdDivider />
<MdDivider Inset="@(true)" />
<MdDivider Orientation="vertical" />
```

## API Reference

### MdDivider Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Orientation` | `string` | `"horizontal"` | Axis: horizontal or vertical. |
| `Inset` | `bool` | `false` | Adds 16dp inline-start margin. |
| `Decorative` | `bool` | `true` | Sets role="none" when purely visual; separator when false. |

