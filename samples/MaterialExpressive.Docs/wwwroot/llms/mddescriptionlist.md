# MdDescriptionList

> Semantic Material Design 3 description list (<dl>/<dt>/<dd>) for structured key/value pairs in 1-3 responsive columns.

## Install

```bash
dotnet nwui add @m3e/mddescriptionlist
```

- **Registry ID:** `mddescriptionlist`
- **Live Demo:** https://systemad.github.io/material-expressive/mddescriptionlist
- **Files:** `MdDescriptionList.nwui`, `MdDescriptionItem.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Horizontal key/value list

```nwui
<MdDescriptionList>
    <MdDescriptionItem Term="Deployment">v0.4.2-m3e</MdDescriptionItem>
    <MdDescriptionItem Term="Region">eu-north-1 (Stockholm)</MdDescriptionItem>
    <MdDescriptionItem Term="Status">
        <MdBadge Variant="tonal">Healthy</MdBadge>
    </MdDescriptionItem>
</MdDescriptionList>
```

### Two-column tonal & stacked layout

```nwui
<MdDescriptionList Columns="@(2)" Layout="stacked" Variant="tonal" Dense="@(true)">
    <MdDescriptionItem Term="Owner">Systemad</MdDescriptionItem>
    <MdDescriptionItem Term="License">MIT</MdDescriptionItem>
    <MdDescriptionItem Term="Repository">github.com/Systemad/material-expressive</MdDescriptionItem>
    <MdDescriptionItem Term="Bundle">AOT WebAssembly · Zero JS</MdDescriptionItem>
</MdDescriptionList>
```

## API Reference

### MdDescriptionList & MdDescriptionItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Columns` | `int` | `1` | Responsive grid columns on sm+ viewports: 1, 2, or 3. |
| `Layout` | `string` | `horizontal` | Item arrangement: horizontal (side-by-side on sm+) or stacked. |
| `Variant` | `string` | `plain` | Surface style: plain or tonal (M3 surface-container-low). |
| `Dense` | `bool` | `false` | Reduces vertical item padding. |
| `Dividers` | `bool` | `true` | Draws subtle M3 outline-variant hairlines between items. |
| `Term` | `string` | `""` | Term label rendered inside <dt> on MdDescriptionItem. |
| `TermSlot` | `Slot?` | `null` | Optional rich term content overriding Term. |

