# MdSlider

> Material Design 3 Expressive slider with thick active/inactive tracks, 4dp handle gap, vertical pill handle, and end stop dot.

## Install

```bash
dotnet nwui add @m3e/mdslider
```

- **Registry ID:** `mdslider`
- **Live Demo:** https://systemad.github.io/material-expressive/mdslider
- **Files:** `MdSlider.cs`
- **NuGet Dependencies:** `NwUi`

## Examples

### Continuous, popup labels & disabled sliders

```nwui
<MdSlider Value="@volume" Labelled="@(true)" ShowValue="@(true)" AriaLabel="Volume" />
<MdSlider DefaultValue="@(35.0)" Disabled="@(true)" Labelled="@(true)" ShowValue="@(true)" AriaLabel="Disabled" />

@code {
    private readonly Signal<double> volume = new(65);
}
```

### Range slider (two non-crossing thumbs)

```nwui
<MdSlider Range="@(true)" StartValue="@rangeStart" EndValue="@rangeEnd" Labelled="@(true)" ShowValue="@(true)" />

@code {
    private readonly Signal<double> rangeStart = new(25);
    private readonly Signal<double> rangeEnd = new(75);
}
```

### Inset icons (smoothly fade near thumb)

```nwui
<MdSlider Size="lg" Value="@mediaVol" Labelled="@(true)">
    <template slot="LeadingIcon"><Icon Of="@Lucide.Volume2" /></template>
    <template slot="LeadingInactiveIcon"><Icon Of="@Lucide.VolumeX" /></template>
    <template slot="TrailingIcon"><Icon Of="@Lucide.Volume2" /></template>
    <template slot="TrailingInactiveIcon"><Icon Of="@Lucide.Volume1" /></template>
</MdSlider>
```

### Discrete tick marks & centered midpoint

```nwui
<MdSlider Value="@stepped" Min="@(0.0)" Max="@(100.0)" Step="@(20.0)" Discrete="@(true)" Labelled="@(true)" ShowValue="@(true)" />
<MdSlider Value="@balance" Min="@(-50.0)" Max="@(50.0)" Step="@(10.0)" Centered="@(true)" Discrete="@(true)" Labelled="@(true)" ShowValue="@(true)" />
```

### Expressive track sizes & ExpandOnDrag

```nwui
<MdSlider Size="xs" DefaultValue="@(45.0)" ExpandOnDrag="@(true)" />
<MdSlider Size="md" DefaultValue="@(65.0)" ExpandOnDrag="@(true)" />
<MdSlider Size="xl" DefaultValue="@(60.0)" />
```

### Vertical sliders (with ExpandOnDrag & popup labels)

```nwui
<MdSlider Orientation="vertical" Size="md" Value="@eqMid" ExpandOnDrag="@(true)" Labelled="@(true)" ShowValue="@(true)" AriaLabel="Mid band" />
```

## API Reference

### MdSlider Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<double>?` | `null` | Controlled numeric value signal for single-thumb sliders. |
| `DefaultValue` | `double` | `50` | Initial value when uncontrolled. |
| `Range` | `bool` | `false` | Enables two-thumb non-crossing range selection. |
| `StartValue / EndValue` | `Signal<double>?` | `null` | Controlled start and end signals in range mode. |
| `DefaultStartValue / DefaultEndValue` | `double` | `25 / 75` | Initial uncontrolled start and end values in range mode. |
| `Min` | `double` | `0` | Minimum slider value. |
| `Max` | `double` | `100` | Maximum slider value. |
| `Step` | `double` | `1` | Step increment. |
| `Size` | `string` | `"sm"` | Track thickness: xs, sm, md, lg, or xl. |
| `Orientation` | `string` | `"horizontal"` | Slider orientation: horizontal or vertical. |
| `Discrete` | `bool` | `false` | Displays step tick dots along the track (up to 25 ticks). |
| `Centered` | `bool` | `false` | Grows active fill outward from the midpoint (50%). |
| `Labelled` | `bool` | `false` | Shows floating inverse-surface value popup pill on hover/drag/focus (including when disabled). |
| `FormatLabel` | `Func<double, string>?` | `null` | Optional custom formatter for floating popup labels. |
| `ExpandOnDrag` | `bool` | `false` | Smoothly expands track thickness while pressing/dragging. |
| `LeadingIcon / TrailingIcon` | `Slot?` | `null` | Inset track icons that swap active/inactive state and fade out near the thumb. |
| `LeadingInactiveIcon / TrailingInactiveIcon` | `Slot?` | `null` | Alternate inset icons shown when on the inactive track. |
| `ShowValue` | `bool` | `false` | Displays the current numeric value readout beside the track. |
| `Disabled` | `bool` | `false` | Disables slider interaction without animating the handle. |
| `AriaLabel` | `string` | `"Slider"` | Accessible label for the native range input. |
| `OnValueChange / OnRangeChange` | `Action?` | `null` | Callbacks invoked when single or range values change. |

