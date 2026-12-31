# MdLoadingIndicator

> Material Design 3 Expressive morphing-shape loading indicator in contained and uncontained styles.

## Install

```bash
dotnet nwui add @m3e/mdloadingindicator
```

- **Registry ID:** `mdloadingindicator`
- **Live Demo:** https://systemad.github.io/material-expressive/mdloadingindicator
- **Files:** `MdLoadingIndicator.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Morph, Star & Ring variants (contained vs uncontained)

```nwui
<MdLoadingIndicator Variant="morph" Contained="@(true)" />
<MdLoadingIndicator Variant="star" Contained="@(true)" Tone="secondary" />
<MdLoadingIndicator Variant="ring" Contained="@(false)" Tone="tertiary" />
```

### Sizes & tonal containers

```nwui
<MdLoadingIndicator Size="sm" />
<MdLoadingIndicator Size="default" Tone="secondary" />
<MdLoadingIndicator Size="lg" Tone="tertiary" />
<MdLoadingIndicator Size="xl" Variant="star" />
```

### Inside cards & status rows

```nwui
<MdCard Variant="elevated" Shape="lg">
    <div class="flex items-center gap-4">
        <MdLoadingIndicator Variant="star" Size="sm" />
        <span>Generating OKLCH palette...</span>
    </div>
</MdCard>
```

## API Reference

### MdLoadingIndicator Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"morph"` | Shape style: morph (expressive blob), star (M3E 4-point scallop), or ring. |
| `Tone` | `string` | `"primary"` | Color role: primary, secondary, or tertiary. |
| `Contained` | `bool` | `true` | Wraps the indicator inside a tonal circular container. |
| `Size` | `string` | `"default"` | Indicator size: sm, default, lg, or xl. |
| `Label` | `string` | `"Loading"` | Accessible aria-label for assistive technologies. |

