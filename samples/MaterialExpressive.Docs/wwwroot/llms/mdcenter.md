# MdCenter

> Layout primitive that centers its children along both axes with optional inline, full-width, and full-height modes.

## Install

```bash
dotnet nwui add @m3e/mdcenter
```

- **Registry ID:** `mdcenter`
- **Live Demo:** https://systemad.github.io/material-expressive/mdcenter
- **Files:** `MdCenter.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Block Center (FullWidth)

```nwui
<MdSurface Tone="low" Outlined="@(true)" Expand="@(true)" class="h-36">
    <MdCenter FullWidth="@(true)" FullHeight="@(true)">
        <MdBadge Variant="primary" Label="Centered" />
    </MdCenter>
</MdSurface>
```

### Inline Center (icon / badge frames)

```nwui
<MdHStack Gap="md">
    <MdCenter Inline="@(true)" class="size-12 rounded-m3-md bg-m3-primary-container text-m3-on-primary-container">A</MdCenter>
    <MdCenter Inline="@(true)" class="size-12 rounded-m3-full bg-m3-secondary-container text-m3-on-secondary-container">B</MdCenter>
</MdHStack>
```

## API Reference

### MdCenter Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Inline` | `bool` | `false` | Uses inline-flex instead of flex. |
| `FullWidth` | `bool` | `false` | Applies w-full. |
| `FullHeight` | `bool` | `false` | Applies h-full. |
| `Padding` | `string?` | `null` | Optional M3 4dp padding: none, xs, sm, md, lg, xl. |

