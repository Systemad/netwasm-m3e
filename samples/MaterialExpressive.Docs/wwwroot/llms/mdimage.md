# MdImage

> Material Design 3 image with aspect-ratio presets, shape tokens, automatic error recovery, tonal fallback, and optional figure caption.

## Install

```bash
dotnet nwui add @m3e/mdimage
```

- **Registry ID:** `mdimage`
- **Live Demo:** https://systemad.github.io/material-expressive/mdimage
- **Files:** `MdImage.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Aspect ratios, M3 shapes & figure caption

```nwui
<MdImage Src="/hero.webp"
         Alt="Mountain landscape"
         AspectRatio="16:9"
         Shape="lg">
    <template slot="Caption">16:9 aspect ratio with lg M3 shape.</template>
</MdImage>
```

### Fallback & automatic error recovery

```nwui
<MdImage Src="@(new Prop<string?>(() => imgSrc.Value))"
         Alt="Recoverable preview image"
         AspectRatio="16:9"
         Shape="lg" />
```

## API Reference

### MdImage Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Src` | `string?` | `null` | Image URL. Changing Src automatically resets any prior load error. |
| `Alt` | `string` | `""` | Alternative text (use empty string for decorative images). |
| `AspectRatio` | `string` | `original` | Aspect ratio preset: original, 1:1, 4:3, 3:2, 16:9, 9:16. |
| `Shape` | `string` | `md` | M3 shape token: none, xs, sm, md, lg, xl, full. |
| `ObjectFit` | `string` | `cover` | Image fit: cover, contain, fill, none. |
| `Loading` | `string` | `lazy` | Native img loading attribute: lazy or eager. |
| `Fallback` | `Slot?` | `null` | Custom fallback content when Src is missing or fails to load. |
| `Caption` | `Slot?` | `null` | Optional caption; wraps in semantic <figure> and <figcaption>. |

