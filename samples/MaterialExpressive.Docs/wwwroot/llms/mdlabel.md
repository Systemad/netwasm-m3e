# MdLabel

> Accessible Material Design 3 standalone form label with For binding, Required indicator, Error state, Disabled state, and Size presets.

## Install

```bash
dotnet nwui add @m3e/mdlabel
```

- **Registry ID:** `mdlabel`
- **Live Demo:** https://systemad.github.io/material-expressive/mdlabel
- **Files:** `MdLabel.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Standalone form labels & states

```nwui
<MdLabel For="email" Required="@(true)">Email address</MdLabel>
<MdLabel Error="@(true)">Invalid input</MdLabel>
<MdLabel Disabled="@(true)">Read-only field</MdLabel>
```

## API Reference

### MdLabel Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `For` | `string?` | `null` | Associates the label with a form control id. |
| `Required` | `bool` | `false` | Appends an error-colored required asterisk (*). |
| `Error` | `bool` | `false` | Applies M3 error text color. |
| `Disabled` | `bool` | `false` | Applies disabled cursor and 38% opacity. |
| `Size` | `string` | `"md"` | Label typography scale: sm, md, lg. |

