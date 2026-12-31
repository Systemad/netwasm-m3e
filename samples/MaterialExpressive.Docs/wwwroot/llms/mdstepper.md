# MdStepper

> Material Design 3 horizontal and vertical stepper with completed/active/upcoming indicators and step content panels.

## Install

```bash
dotnet nwui add @m3e/mdstepper
```

- **Registry ID:** `mdstepper`
- **Live Demo:** https://systemad.github.io/material-expressive/mdstepper
- **Files:** `MdStepper.nwui`, `MdStep.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Horizontal stepper

```nwui
<MdStepper ActiveStep="@step">
    <MdStep Index="@(0)" Title="Choose seed">...</MdStep>
    <MdStep Index="@(1)" Title="Select variant">...</MdStep>
    <MdStep Index="@(2)" Title="Publish">...</MdStep>
</MdStepper>
```

### Vertical stepper

```nwui
<MdStepper Orientation="vertical" DefaultStep="@(1)">
    <MdStep Index="@(0)" Title="Install">...</MdStep>
    <MdStep Index="@(1)" Title="Add components">...</MdStep>
</MdStepper>
```

## API Reference

### MdStepper & MdStep Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Orientation` | `string` | `"horizontal"` | Layout axis: horizontal or vertical. |
| `ActiveStep` | `Signal<int>?` | `null` | Controlled 0-based active step index. |
| `DefaultStep` | `int` | `0` | Initial step index when uncontrolled. |
| `Step.Index` | `int` | `0` | 0-based position of the MdStep. |
| `Step.Title / Description` | `string` | `""` | Step heading and optional subtitle. |
| `Step.Disabled` | `bool` | `false` | Disables clicking the step header. |

