# MdSlider

> Material Design 3 Expressive slider with thick active/inactive tracks, 4dp handle gap, vertical pill handle, and end stop dot.

## Install

```bash
dotnet nwui add @m3e/mdslider
```

- **Registry ID:** `mdslider`
- **Live Demo:** https://systemad.github.io/netwasm-m3e/mdslider
- **Files:** `MdSlider.cs`
- **NuGet Dependencies:** `NwUi`

## Examples

### Continuous & disabled sliders

```nwui
<MdSlider Value="@volume" ShowValue="@(true)" AriaLabel="Volume" />
<MdSlider DefaultValue="@(35.0)" Disabled="@(true)" ShowValue="@(true)" AriaLabel="Disabled" />
```

### Discrete tick marks & centered midpoint

```nwui
<MdSlider Value="@stepped" Min="@(0.0)" Max="@(100.0)" Step="@(20.0)" Discrete="@(true)" ShowValue="@(true)" />
<MdSlider Value="@balance" Min="@(-50.0)" Max="@(50.0)" Step="@(10.0)" Centered="@(true)" Discrete="@(true)" ShowValue="@(true)" />
```

### Expressive track sizes (xs, sm, md, lg, xl)

```nwui
<MdSlider Size="xs" DefaultValue="@(45.0)" />
<MdSlider Size="md" DefaultValue="@(65.0)" />
<MdSlider Size="xl" DefaultValue="@(60.0)" />
```

### Vertical sliders

```nwui
<MdSlider Orientation="vertical" Size="md" Value="@eqMid" ShowValue="@(true)" AriaLabel="Mid band" />
```

## API Reference

### MdSlider Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<double>?` | `null` | Controlled numeric value signal. |
| `DefaultValue` | `double` | `50` | Initial value when uncontrolled. |
| `Min` | `double` | `0` | Minimum slider value. |
| `Max` | `double` | `100` | Maximum slider value. |
| `Step` | `double` | `1` | Step increment. |
| `Size` | `string` | `"sm"` | Track thickness: xs, sm, md, lg, or xl. |
| `Orientation` | `string` | `"horizontal"` | Slider orientation: horizontal or vertical. |
| `Discrete` | `bool` | `false` | Displays step tick dots along the track (up to 25 ticks). |
| `Centered` | `bool` | `false` | Grows active fill outward from the midpoint (50%). |
| `ShowValue` | `bool` | `false` | Displays the current numeric value readout. |
| `Disabled` | `bool` | `false` | Disables slider interaction. |
| `AriaLabel` | `string` | `"Slider"` | Accessible label for the native range input. |
| `OnValueChange` | `Action<double>?` | `null` | Callback invoked on input change. |

