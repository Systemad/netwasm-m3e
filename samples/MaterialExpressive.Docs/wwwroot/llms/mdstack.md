# MdStack

> 1D flex layout primitives (MdStack, MdHStack, MdVStack, MdStackItem, MdSpacer) with typed gap scale, alignment, justification, and wrapping.

## Install

```bash
dotnet nwui add @m3e/mdstack
```

- **Registry ID:** `mdstack`
- **Live Demo:** https://systemad.github.io/material-expressive/mdstack
- **Files:** `MdStack.nwui`, `MdHStack.nwui`, `MdVStack.nwui`, `MdStackItem.nwui`, `MdSpacer.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### MdVStack (vertical)

```nwui
<MdVStack Gap="sm" FullWidth="@(true)">
    <MdSurface Tone="low" Outlined="@(true)">Row 1</MdSurface>
    <MdSurface Tone="low" Outlined="@(true)">Row 2</MdSurface>
    <MdSurface Tone="low" Outlined="@(true)">Row 3</MdSurface>
</MdVStack>
```

### MdHStack with MdSpacer & MdStackItem

```nwui
<MdHStack Gap="sm" FullWidth="@(true)">
    <MdAvatar Fallback="NW" />
    <MdStackItem Grow="@(true)">
        <p class="truncate text-sm font-medium">MaterialExpressive</p>
    </MdStackItem>
    <MdButton Variant="tonal" Size="xs">Follow</MdButton>
</MdHStack>

<MdHStack Gap="sm" FullWidth="@(true)">
    <MdBadge Variant="primary" Label="Start" />
    <MdSpacer />
    <MdBadge Variant="tertiary" Label="End" />
</MdHStack>
```

### Unified MdStack with Direction & Justify

```nwui
<MdStack Direction="horizontal" Gap="md" Align="center" Justify="between" FullWidth="@(true)" Wrap="@(true)">
    <MdButton Variant="filled" Size="sm">Primary</MdButton>
    <MdButton Variant="tonal" Size="sm">Secondary</MdButton>
    <MdButton Variant="outlined" Size="sm">Tertiary</MdButton>
</MdStack>
```

## API Reference

### MdStack / MdHStack / MdVStack Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Direction` | `string` | `"vertical"` | MdStack only: vertical or horizontal. |
| `Gap` | `string` | `"md"` | Spacing between items: none, xs, sm, md, lg, xl. |
| `Align` | `string` | `"stretch" / "center"` | Cross-axis alignment: start, center, end, stretch, baseline. MdHStack defaults to center. |
| `Justify` | `string` | `"start"` | Main-axis justification: start, center, end, between, around, evenly. |
| `Wrap` | `bool` | `false` | Allows items to wrap onto multiple lines. |
| `FullWidth` | `bool` | `false` | Stretches stack to w-full. |
| `Inline` | `bool` | `false` | Uses inline-flex instead of flex. |
| `Padding` | `string?` | `null` | Optional M3 4dp padding: none, xs, sm, md, lg, xl. |

### MdStackItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Grow` | `bool` | `false` | Applies min-w-0 flex-1 so the item fills remaining space. |
| `Shrink` | `bool` | `true` | Set false to apply shrink-0. |
| `AlignSelf` | `string` | `"auto"` | Overrides parent Align: auto, start, center, end, stretch, baseline. |

