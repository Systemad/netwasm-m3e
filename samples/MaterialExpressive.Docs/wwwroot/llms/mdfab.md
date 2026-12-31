# MdFab

> Material Design 3 Expressive floating action button (small, standard, large, and extended) with container tone variants.

## Install

```bash
dotnet nwui add @m3e/mdfab
```

- **Registry ID:** `mdfab`
- **Live Demo:** https://systemad.github.io/material-expressive/mdfab
- **Files:** `MdFab.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Sizes (sm, default, lg)

```nwui
<MdFab Size="sm" Variant="primary" aria-label="Small"><Icon Of="@Lucide.Plus" /></MdFab>
<MdFab Size="default" Variant="primary" aria-label="Default"><Icon Of="@Lucide.Plus" /></MdFab>
<MdFab Size="lg" Variant="primary" aria-label="Large"><Icon Of="@Lucide.Plus" /></MdFab>
```

### Color tones (primary, secondary, tertiary, surface)

```nwui
<MdFab Variant="primary" aria-label="Primary"><Icon Of="@Lucide.Pencil" /></MdFab>
<MdFab Variant="secondary" aria-label="Secondary"><Icon Of="@Lucide.Share2" /></MdFab>
<MdFab Variant="tertiary" aria-label="Tertiary"><Icon Of="@Lucide.Sparkles" /></MdFab>
<MdFab Variant="surface" aria-label="Surface"><Icon Of="@Lucide.Bookmark" /></MdFab>
```

### Extended FABs

```nwui
<MdFab Extended="@(true)" Variant="primary"><Icon Of="@Lucide.Pencil" /><span>Compose</span></MdFab>
<MdFab Extended="@(true)" Variant="tertiary"><Icon Of="@Lucide.Sparkles" /><span>Generate</span></MdFab>
```

## API Reference

### MdFab Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"primary"` | Color container: primary, secondary, tertiary, or surface. |
| `Size` | `string` | `"default"` | FAB size: sm (40dp), default (56dp), or lg (96dp). |
| `Extended` | `bool` | `false` | Expands horizontally to fit icon + label. |
| `Disabled` | `bool` | `false` | Disables interaction. |
| `OnClick` | `Action?` | `null` | Click callback. |

