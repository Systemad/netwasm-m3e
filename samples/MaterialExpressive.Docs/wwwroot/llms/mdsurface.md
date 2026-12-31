# MdSurface

> Material Design 3 tonal surface container with surface-container hierarchy, elevation, shape, padding, outline, and expand fill.

## Install

```bash
dotnet nwui add @m3e/mdsurface
```

- **Registry ID:** `mdsurface`
- **Live Demo:** https://systemad.github.io/material-expressive/mdsurface
- **Files:** `MdSurface.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### M3 Surface Container hierarchy

```nwui
<MdSurface Tone="lowest" Shape="xs" Outlined="@(true)">Surface Container Lowest</MdSurface>
<MdSurface Tone="low" Shape="xs">Surface Container Low</MdSurface>
<MdSurface Tone="default" Shape="xs" Padding="lg">Surface Container</MdSurface>
<MdSurface Tone="high" Shape="xs">Surface Container High</MdSurface>
<MdSurface Tone="highest" Shape="xs">Surface Container Highest</MdSurface>
```

### Elevation, outline & accent containers

```nwui
<MdSurface Tone="low" Elevation="1" Shape="lg">Elevation 1</MdSurface>
<MdSurface Tone="primary" Shape="lg">Primary container</MdSurface>
```

### Expand fill inside a flex container

```nwui
<div class="flex h-36 gap-3">
    <MdSurface Tone="low" Outlined="@(true)" class="w-36 shrink-0">Fixed pane</MdSurface>
    <MdSurface Tone="high" Expand="@(true)" Shape="lg">Expanded surface</MdSurface>
</div>
```

## API Reference

### MdSurface Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Tone` | `string` | `"default"` | Tonal role: surface, lowest, low, default, high, highest, primary, secondary, tertiary. |
| `Elevation` | `int` | `0` | M3 shadow elevation level (0..3). |
| `Shape` | `string` | `"md"` | M3 corner token: none, xs, sm, md, lg, xl, full. |
| `Padding` | `string` | `"default"` | Inner spacing: none, sm, default, lg. |
| `Outlined` | `bool` | `false` | Adds a 1px M3 outline-variant border. |
| `Expand` | `bool` | `false` | Fills available parent space (flex-1 h-full w-full). |

