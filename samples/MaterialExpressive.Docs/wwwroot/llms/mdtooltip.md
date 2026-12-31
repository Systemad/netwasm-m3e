# MdTooltip

> Material Design 3 plain and rich tooltips powered by NwUi.Primitives Tooltip.

## Install

```bash
dotnet nwui add @m3e/mdtooltip
```

- **Registry ID:** `mdtooltip`
- **Live Demo:** https://systemad.github.io/material-expressive/mdtooltip
- **Files:** `MdTooltip.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdbutton`

## Examples

### Plain & rich tooltips (NwUi.Primitives)

```nwui
<MdTooltipProvider>
    <MdTooltip>
        <MdTooltipTrigger><MdButton Variant="outlined">Hover me</MdButton></MdTooltipTrigger>
        <MdTooltipContent Variant="plain">Quick hint</MdTooltipContent>
    </MdTooltip>
</MdTooltipProvider>
```

## API Reference

### MdTooltip Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Provider.DelayMs` | `int` | `350` | Hover delay before opening. |
| `Open` | `Signal<bool>?` | `null` | Controlled visibility signal. |
| `Content.Variant` | `string` | `"plain"` | Style: plain (inverse surface) or rich (surface-container card). |
| `Content.Side` | `string` | `"top"` | Placement: top, bottom, left, or right. |

