# MdButton

> Material Design 3 Expressive button with 5 color variants, 5 sizes, round/square press shape morphing, and optional toggle selection.

## Install

```bash
dotnet nwui add @m3e/mdbutton
```

- **Registry ID:** `mdbutton`
- **Live Demo:** https://systemad.github.io/material-expressive/mdbutton
- **Files:** `MdButton.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Variants

```nwui
<MdButton Variant="filled">Filled</MdButton>
<MdButton Variant="tonal">Tonal</MdButton>
<MdButton Variant="elevated">Elevated</MdButton>
<MdButton Variant="outlined">Outlined</MdButton>
<MdButton Variant="text">Text</MdButton>
```

### Expressive sizes (xs, sm, md, lg, xl)

```nwui
<MdButton Variant="tonal" Size="xs">XS</MdButton>
<MdButton Variant="tonal" Size="sm">Small</MdButton>
<MdButton Variant="tonal" Size="md">Medium</MdButton>
<MdButton Variant="tonal" Size="lg">Large</MdButton>
<MdButton Variant="tonal" Size="xl">XL</MdButton>
```

### Round vs square shapes

```nwui
<MdButton Variant="filled" Shape="round">Round pill</MdButton>
<MdButton Variant="filled" Shape="square">Square</MdButton>
```

### Toggle & shape morph

```nwui
<MdButton Variant="filled" Toggle="@(true)" Selected="@favorite">Favorite</MdButton>
<MdButton Variant="tonal" Shape="square" Toggle="@(true)" DefaultSelected="@(true)">Square toggle</MdButton>
```

### Loading indicators (morph, circular & wavy across all sizes)

```nwui
<MdButton Variant="tonal" Size="md" Loading="@(true)" LoadingIndicator="morph">Medium</MdButton>
<MdButton Variant="tonal" Size="md" Loading="@(true)" LoadingIndicator="circular">Medium</MdButton>
<MdButton Variant="tonal" Size="md" Loading="@(true)" LoadingIndicator="wavy">Medium</MdButton>
```

### Async toggle & action animations

```nwui
<MdButton Variant="tonal" Toggle="@(true)" Selected="@notificationsOn" Loading="@busy" LoadingIndicator="circular" OnClick="@ToggleAsync">
    <span>Notifications</span>
</MdButton>
```

### Full-width & link buttons (Href)

```nwui
<MdButton Variant="filled" FullWidth="@(true)">Full-width primary action</MdButton>
<MdButton Variant="tonal" Href="#mdbutton">Link button</MdButton>
<MdButton Variant="outlined" Href="#mdbutton" Disabled="@(true)">Disabled link</MdButton>
```

### Loading label & positions (start, end, center)

```nwui
<MdButton Variant="filled" Loading="@(true)" LoadingIndicator="circular" LoadingPosition="start" LoadingLabel="Saving...">Save changes</MdButton>
<MdButton Variant="tonal" Loading="@(true)" LoadingIndicator="circular" LoadingPosition="end" LoadingLabel="Uploading...">Upload file</MdButton>
<MdButton Variant="outlined" Loading="@(true)" LoadingIndicator="circular" LoadingPosition="center">Fixed width label</MdButton>
```

## API Reference

### MdButton Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"filled"` | Color style: filled, tonal, elevated, outlined, or text. |
| `Size` | `string` | `"sm"` | M3E size: xs, sm, md, lg, or xl. |
| `Shape` | `string` | `"round"` | Corner shape: round (pill) or square. |
| `Toggle` | `bool` | `false` | Enables stateful toggle morphing between round and square. |
| `AutoToggle` | `bool` | `true` | When false, keeps toggle styling/ARIA while letting OnClick update Selected asynchronously. |
| `Selected` | `Signal<bool>?` | `null` | Controlled toggle selection signal. |
| `DefaultSelected` | `bool` | `false` | Initial toggle state when uncontrolled. |
| `Disabled` | `bool` | `false` | Disables clicks and dims surface. |
| `Loading` | `bool` | `false` | Shows an inline M3E loading indicator, sets aria-busy="true", and blocks clicks. |
| `LoadingIndicator` | `string` | `"morph"` | Indicator style when Loading is true: morph, circular, or wavy. |
| `LoadingLabel` | `string?` | `null` | Optional text shown in place of ChildContent while Loading is true. |
| `LoadingPosition` | `string` | `"start"` | Loader placement while Loading is true: start, end, or center (keeps width fixed). |
| `FullWidth` | `bool` | `false` | Spans 100% of the parent container width. |
| `Href` | `string?` | `null` | When non-empty, renders a semantic anchor (<a>) styled as a button. |
| `Type` | `string` | `"button"` | HTML button type attribute. |
| `OnClick` | `Action?` | `null` | Click callback. |

