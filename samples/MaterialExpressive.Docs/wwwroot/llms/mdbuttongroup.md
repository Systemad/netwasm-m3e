# MdButtonGroup

> Material Design 3 Expressive connected and standard button group with spring corner morphing on selection.

## Install

```bash
dotnet nwui add @m3e/mdbuttongroup
```

- **Registry ID:** `mdbuttongroup`
- **Live Demo:** https://systemad.github.io/material-expressive/mdbuttongroup
- **Files:** `MdButtonGroup.nwui`, `MdButtonGroupItem.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Connected (segmented)

```nwui
<MdButtonGroup Value="@viewMode" aria-label="View mode">
    <MdButtonGroupItem Value="day">Day</MdButtonGroupItem>
    <MdButtonGroupItem Value="week">Week</MdButtonGroupItem>
    <MdButtonGroupItem Value="month">Month</MdButtonGroupItem>
</MdButtonGroup>
<span>Selected: @(viewMode.Value ?? "")</span>

@code {
    private readonly Signal<string?> viewMode = new("week");
}
```

### Standard expressive group

```nwui
<MdButtonGroup Variant="standard" DefaultValue="walk" aria-label="Travel mode">
    <MdButtonGroupItem Value="walk">Walk</MdButtonGroupItem>
    <MdButtonGroupItem Value="bike">Bike</MdButtonGroupItem>
    <MdButtonGroupItem Value="drive">Drive</MdButtonGroupItem>
</MdButtonGroup>
```

### Full width

```nwui
<MdButtonGroup FullWidth="@(true)" DefaultValue="all" aria-label="Filter scope">
    <MdButtonGroupItem Value="all">All</MdButtonGroupItem>
    <MdButtonGroupItem Value="active">Active</MdButtonGroupItem>
    <MdButtonGroupItem Value="done">Done</MdButtonGroupItem>
</MdButtonGroup>
```

## API Reference

### MdButtonGroup Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"connected"` | Group layout: connected (segmented) or standard. |
| `Size` | `string` | `"sm"` | Button size: xs, sm, md, lg, xl. |
| `FullWidth` | `bool` | `false` | Stretches items evenly across available width. |
| `Value` | `Signal<string?>?` | `null` | Controlled selected item value. |
| `DefaultValue` | `string?` | `null` | Initial selected value when uncontrolled. |
| `OnValueChange` | `Action<string?>?` | `null` | Callback when selection changes. |
| `Disabled` | `bool` | `false` | Disables all items in the group. |

