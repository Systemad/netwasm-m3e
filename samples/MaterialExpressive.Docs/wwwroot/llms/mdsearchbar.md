# MdSearchBar

> Material Design 3 Expressive pill search bar and filterable results view powered by NwUi.Primitives Command.

## Install

```bash
dotnet nwui add @m3e/mdsearchbar
```

- **Registry ID:** `mdsearchbar`
- **Live Demo:** https://systemad.github.io/material-expressive/mdsearchbar
- **Files:** `MdSearchBar.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`

## Examples

### Filterable pill search bar (NwUi.Primitives Command)

```nwui
<MdSearchBar Search="@query">
    <MdSearchInput Placeholder="Search M3 components..." />
    <MdSearchList>
        <MdSearchEmpty>No matches.</MdSearchEmpty>
        <MdSearchItem Value="Button" OnSelect="@(v => {})">Button</MdSearchItem>
    </MdSearchList>
</MdSearchBar>
```

## API Reference

### MdSearchBar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Search` | `Signal<string>?` | `null` | Controlled search query signal. |
| `ShouldFilter` | `bool` | `true` | Automatically filters MdSearchItem children by query. |
| `Label` | `string` | `"Search"` | Accessible command region label. |
| `Input.Placeholder` | `string` | `"Search..."` | Input placeholder text. |
| `Item.OnSelect` | `Action<string>?` | `null` | Callback invoked when a result is chosen. |

