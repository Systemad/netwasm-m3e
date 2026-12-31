# MdChart

> Pure C# SVG Material Design 3 Expressive charts (Line, Area, Bar) and MdSparkline with dynamic M3E OKLCH colors, interactive tooltips, legends, keyboard navigation, and accessible screen-reader tables.

## Install

```bash
dotnet nwui add @m3e/mdchart
```

- **Registry ID:** `mdchart`
- **Live Demo:** https://systemad.github.io/material-expressive/mdchart
- **Files:** `MdChart.cs`, `MdChartData.cs`, `MdChartFrame.cs`, `MdChartMath.cs`, `MdSparkline.cs`
- **NuGet Dependencies:** `NwUi`

## Examples

### Interactive Area / Line / Bar chart (dynamic M3E OKLCH palette)

```nwui
new MdChart
{
    Label = "Monthly active visitors by platform",
    Labels = ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],
    Series =
    [
        new("Desktop", [186, 305, 237, 273, 309, 344]),
        new("Mobile", [80, 160, 120, 190, 210, 240]),
    ],
    Type = MdChartType.Area,
    Curve = MdChartCurve.Smooth,
    ShowLegend = true,
}
```

### Mixed Bar + Line combo chart with custom formatting

```nwui
new MdChart
{
    Label = "Monthly revenue vs target",
    Labels = ["Q1-1", "Q1-2", "Q1-3", "Q2-1", "Q2-2", "Q2-3"],
    Series =
    [
        new("Revenue ($k)", [42, 58, 51, 69, 74, 88]) { Type = MdChartType.Bar },
        new("Target ($k)", [45, 52, 55, 64, 70, 80]) { Type = MdChartType.Line },
    ],
    ShowDots = true,
    Format = v => "$" + v.ToString("0") + "k",
}
```

### Horizontal bar chart with value labels

```nwui
new MdChart
{
    Label = "Component adoption by category",
    Labels = ["Data Table", "Buttons", "Navigation", "Dialogs", "Charts"],
    Series = [new("Installs", [94, 88, 76, 68, 54])],
    Type = MdChartType.Bar,
    Horizontal = true,
    ShowValues = true,
    Format = v => v.ToString("0") + "%",
}
```

### Curve styles & data point dots

```nwui
new MdChart
{
    Labels = ["00:00", "04:00", "08:00", "12:00", "16:00", "20:00"],
    Series = [new("Edge EU", [120, 95, 310, 480, 440, 290])],
    Type = MdChartType.Line,
    Curve = MdChartCurve.Step,
    ShowDots = true,
}
```

### MdSparkline inline KPI trends

```nwui
new MdSparkline
{
    Label = "Active users trend",
    Values = [8200, 9100, 8800, 10200, 11100, 12480],
    Type = MdChartType.Area,
}
```

## API Reference

### MdChart & MdSparkline Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Labels` | `Prop<IReadOnlyList<string>>` | `Empty` | Category labels along the primary axis. |
| `Series` | `Prop<IReadOnlyList<MdChartSeries>>` | `Empty` | Data series rendered with --m3-chart-1..5 tokens. |
| `Type` | `Prop<MdChartType>` | `Line` | Default series style: Line, Area, or Bar. |
| `Curve` | `Prop<MdChartCurve>` | `Smooth` | Line interpolation: Smooth, Straight, or Step. |
| `Stacked` | `Prop<bool>` | `false` | Stacks bars or areas vertically. |
| `Horizontal` | `Prop<bool>` | `false` | Draws horizontal bars with categories on the Y-axis. |
| `ShowLegend` | `Prop<bool>` | `true` | Shows interactive legend pills that toggle series visibility. |
| `Label` | `string?` | `null` | Accessible chart name and screen-reader table caption. |
| `MdSparkline.Values` | `Prop<double[]>` | `Empty` | Compact axis-free trend values for KPI cards. |

