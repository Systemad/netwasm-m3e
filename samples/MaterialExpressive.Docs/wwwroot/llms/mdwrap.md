# MdWrap

> Wrapping flex container for chips, badges, tags, and responsive button clusters with typed gap and alignment.

## Install

```bash
dotnet nwui add @m3e/mdwrap
```

- **Registry ID:** `mdwrap`
- **Live Demo:** https://systemad.github.io/material-expressive/mdwrap
- **Files:** `MdWrap.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Wrapping chip cluster

```nwui
<MdWrap Gap="sm" FullWidth="@(true)">
    <MdChip Variant="filter" DefaultSelected="@(true)">Material 3</MdChip>
    <MdChip Variant="filter">Dynamic Color</MdChip>
    <MdChip Variant="filter">RTL Ready</MdChip>
</MdWrap>
```

### Centered wrap with larger gap

```nwui
<MdWrap Gap="md" Justify="center" FullWidth="@(true)">
    <MdButton Variant="filled" Size="sm">Save</MdButton>
    <MdButton Variant="tonal" Size="sm">Duplicate</MdButton>
    <MdButton Variant="outlined" Size="sm">Export</MdButton>
</MdWrap>
```

## API Reference

### MdWrap Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Gap` | `string` | `"sm"` | Spacing between wrapped items: none, xs, sm, md, lg, xl. |
| `Align` | `string` | `"center"` | Cross-axis alignment: start, center, end, stretch, baseline. |
| `Justify` | `string` | `"start"` | Main-axis justification: start, center, end, between, around, evenly. |
| `FullWidth` | `bool` | `false` | Applies w-full. |
| `Padding` | `string?` | `null` | Optional M3 4dp padding: none, xs, sm, md, lg, xl. |

