# MdProgress

> Material Design 3 Expressive linear and circular progress indicator with flat and animated wavy variants, track gap, and stop dot.

## Install

```bash
dotnet nwui add @m3e/mdprogress
```

- **Registry ID:** `mdprogress`
- **Live Demo:** https://systemad.github.io/material-expressive/mdprogress
- **Files:** `MdProgress.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Linear determinate (wavy & flat)

```nwui
<MdProgress Variant="wavy" Value="@progress" aria-label="Wavy progress" />
<MdProgress Variant="flat" Value="@progress" aria-label="Flat progress" />
```

### Linear indeterminate (M3 two-segment easing)

```nwui
<MdProgress Variant="flat" aria-label="Flat indeterminate progress" />
<MdProgress Variant="wavy" aria-label="Wavy indeterminate progress" />
```

### Circular (flat, wavy & center readout)

```nwui
<MdProgress Shape="circular" Variant="flat" Size="@(56)" Value="@progress" aria-label="Circular flat">62</MdProgress>
<MdProgress Shape="circular" Variant="wavy" Size="@(56)" Value="@progress" aria-label="Circular wavy">62</MdProgress>
<MdProgress Shape="circular" Variant="flat" aria-label="Circular flat indeterminate" />
<MdProgress Shape="circular" Variant="wavy" aria-label="Circular wavy indeterminate" />
```

### Changing thickness (4px – 12px)

```nwui
<MdProgress Variant="flat" Value="@(50)" Thickness="@(8)" aria-label="Thick flat linear" />
<MdProgress Variant="wavy" Value="@(50)" Thickness="@(8)" aria-label="Thick wavy linear" />
<MdProgress Shape="circular" Variant="wavy" Size="@(56)" Value="@(50)" Thickness="@(8)" aria-label="Thick circular wavy">50</MdProgress>
```

## API Reference

### MdProgress Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `double?` | `null` | Determinate progress value (0..Max). Omit for indeterminate. |
| `Max` | `double` | `100` | Maximum value for determinate progress. |
| `Shape` | `string` | `"linear"` | Indicator shape: linear or circular. |
| `Variant` | `string` | `"flat"` | Appearance: flat or wavy (animated M3E sine wave / rounded-star ring, flattens at <=10% and >=95%). |
| `Thickness` | `int` | `4` | Stroke/track thickness in pixels (clamped 2..12). |
| `Size` | `int` | `48` | Circular diameter in pixels (clamped 24..128). |
| `ChildContent` | `Slot?` | `null` | Optional centered label inside circular progress (e.g. percentage readout). |

