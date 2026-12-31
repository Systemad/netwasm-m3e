# MdIcon

> Material Design 3 icon wrapper around NwUi.Icons.Icon with semantic M3E tones and size presets.

## Install

```bash
dotnet nwui add @m3e/mdicon
```

- **Registry ID:** `mdicon`
- **Live Demo:** https://systemad.github.io/material-expressive/mdicon
- **Files:** `MdIcon.nwui`
- **NuGet Dependencies:** `NwUi`, `NwUi.Icons`

## Examples

### Semantic M3E tones

```nwui
<MdIcon Of="@Lucide.Sparkles" Tone="primary" />
<MdIcon Of="@Lucide.Heart" Tone="tertiary" />
<MdIcon Of="@Lucide.Trash" Tone="error" Label="Delete" />
```

### Size presets

```nwui
<MdIcon Of="@Lucide.Star" Size="xs" Tone="primary" />
<MdIcon Of="@Lucide.Star" Size="sm" Tone="primary" />
<MdIcon Of="@Lucide.Star" Size="md" Tone="primary" />
<MdIcon Of="@Lucide.Star" Size="lg" Tone="primary" />
<MdIcon Of="@Lucide.Star" Size="xl" Tone="primary" />
```

### Outlined vs Filled

```nwui
<MdIcon Of="@Lucide.Heart" Tone="error" Filled="@(true)" />
<MdIcon Of="@Lucide.Star" Tone="primary" Filled="@(true)" />
<MdIcon Of="@Lucide.Bookmark" Tone="tertiary" Filled="@(true)" />
```

## API Reference

### MdIcon Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Of` | `IconData` | `required` | Lucide icon data from NwUi.Icons (AOT-trimmable, no reflection). |
| `Size` | `string` | `md` | Preset size: xs (16px), sm (20px), md (24px), lg (32px), xl (40px). |
| `Tone` | `string` | `inherit` | Semantic M3 color role: inherit, primary, secondary, tertiary, error, on-surface, on-surface-variant. |
| `Filled` | `bool` | `false` | Applies fill-current (best with closed icons such as Heart, Star, Bookmark, Bell). |
| `Label` | `string?` | `null` | Accessible label (sets role="img" and aria-label). Omit for decorative icons. |
| `StrokeWidth` | `string` | `2` | SVG stroke width on the 24x24 grid. |

