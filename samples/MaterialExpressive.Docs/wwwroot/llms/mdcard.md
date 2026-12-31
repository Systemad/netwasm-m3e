# MdCard

> Material Design 3 card and clickable card containers with elevated, filled, and outlined surface-container variants and M3 corner tokens.

## Install

```bash
dotnet nwui add @m3e/mdcard
```

- **Registry ID:** `mdcard`
- **Live Demo:** https://systemad.github.io/material-expressive/mdcard
- **Files:** `MdCard.nwui`, `MdClickableCard.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Surface-container variants

```nwui
<MdCard Variant="elevated" Shape="lg">...</MdCard>
<MdCard Variant="filled" Shape="lg">...</MdCard>
<MdCard Variant="outlined" Shape="lg">...</MdCard>
```

### Media cards (MediaPosition: top, start, end)

```nwui
<MdCard Variant="elevated" Shape="xl" Image="/hero.jpg" ImageAlt="Cover" MediaPosition="top">
    <h3 class="text-lg font-semibold">Material 3 Expressive</h3>
    <p class="text-sm text-m3-on-surface-variant">Body content is automatically padded.</p>
</MdCard>

<MdCard Variant="outlined" Shape="lg" MediaPosition="start" MediaSize="sm">
    <template slot="Media"><div class="h-full w-full bg-m3-tertiary-container" /></template>
    <h3 class="text-base font-semibold">Side media (start)</h3>
</MdCard>
```

### Clickable cards (vertical, horizontal & link)

```nwui
<MdClickableCard Variant="elevated" Shape="lg" OnClick="@OnAction">...</MdClickableCard>
<MdClickableCard Variant="outlined" Shape="lg" Orientation="horizontal" Href="/themes">...</MdClickableCard>
```

### Selectable cards (vertical & horizontal)

```nwui
<MdClickableCard Variant="elevated" Shape="lg" Selected="@(plan == "starter")" OnClick="@(() => plan = "starter")">...</MdClickableCard>
<MdClickableCard Variant="outlined" Shape="lg" Orientation="horizontal" Selected="@(layout == "compact")" OnClick="@(() => layout = "compact")">...</MdClickableCard>
```

## API Reference

### MdCard Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"elevated"` | Surface tier: elevated, filled, or outlined. |
| `Shape` | `string` | `"md"` | Corner radius token: md, lg, or xl. |
| `Orientation` | `string` | `"vertical"` | Content flow: vertical (flex-col) or horizontal (flex-row items-center). |
| `Interactive` | `bool` | `false` | Enables hover state layer and interactive elevation. |
| `Selected` | `bool` | `false` | Highlights card with primary ring and secondary-container tint. |
| `Flush` | `bool` | `false` | Removes default padding and clips edge-to-edge media headers to card corners. |
| `Image` | `string?` | `null` | Image URL rendered edge-to-edge in the card media region (auto-enables padded body). |
| `ImageAlt` | `string?` | `null` | Accessible alt text for Image. |
| `Media` | `Slot?` | `null` | Custom media slot (banner, SVG, illustration) when not using Image. |
| `MediaPosition` | `string` | `"top"` | Media placement: top, start, end, or bottom (RTL-safe). |
| `MediaSize` | `string` | `"md"` | Media band height/width: sm, md, or lg. |
| `ChildContent` | `Slot?` | `null` | Card body content. |

### MdClickableCard Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"elevated"` | Surface tier: elevated, filled, or outlined. |
| `Shape` | `string` | `"md"` | Corner radius token: md, lg, or xl. |
| `Orientation` | `string` | `"vertical"` | Content flow: vertical (flex-col) or horizontal (flex-row items-center). |
| `Selected` | `bool` | `false` | Highlights card with primary ring and secondary-container tint. |
| `Flush` | `bool` | `false` | Removes default padding for edge-to-edge media headers. |
| `Image / Media` | `string? / Slot?` | `null` | Edge-to-edge image URL or custom media slot. |
| `MediaPosition / MediaSize` | `string` | `"top" / "md"` | Media placement (top, start, end, bottom) and size (sm, md, lg). |
| `Disabled` | `bool` | `false` | Disables click/navigation and applies 38% opacity. |
| `Href` | `string?` | `null` | When set, renders as an anchor (<a>) instead of a <button>. |
| `OnClick` | `Action?` | `null` | Click callback when rendered as a button. |
| `ChildContent` | `Slot?` | `null` | Card body content. |

