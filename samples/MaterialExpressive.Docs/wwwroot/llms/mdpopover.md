# MdPopover

> Material Design 3 Expressive anchored popover panel powered by NwUi.Primitives Popover.

## Install

```bash
dotnet nwui add @m3e/mdpopover
```

- **Registry ID:** `mdpopover`
- **Live Demo:** https://systemad.github.io/material-expressive/mdpopover
- **Files:** `MdPopover.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdbutton`

## Examples

### Anchored rich popover

```nwui
<MdPopover>
    <MdPopoverTrigger Variant="tonal">Quick settings</MdPopoverTrigger>
    <MdPopoverContent aria-label="Quick settings">
        <p>Popover content</p>
        <MdPopoverClose>Done</MdPopoverClose>
    </MdPopoverContent>
</MdPopover>
```

### Placement presets (Side & Align)

```nwui
<MdPopover>
    <MdPopoverTrigger Variant="outlined">Top Start</MdPopoverTrigger>
    <MdPopoverContent Side="top" Align="start" aria-label="Top start">
        <p>Anchored to top-start of trigger.</p>
    </MdPopoverContent>
</MdPopover>
```

## API Reference

### MdPopoverContent Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Side` | `string` | `"bottom"` | Preferred side: bottom, top, left, right (flips automatically on collision). |
| `Align` | `string` | `"center"` | Alignment along trigger: start, center, end. |
| `SideOffset` | `double` | `8` | Gap in pixels between trigger and popover. |
| `AutoFocus` | `bool` | `true` | Moves focus into the panel when opened. |

