# MdPaginator

> Material Design 3 paginator with item range readout and RTL-aware first/previous/next/last navigation.

## Install

```bash
dotnet nwui add @m3e/mdpaginator
```

- **Registry ID:** `mdpaginator`
- **Live Demo:** https://systemad.github.io/material-expressive/mdpaginator
- **Files:** `MdPaginator.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Range readout & RTL-aware controls

```nwui
<MdPaginator Page="@page" TotalItems="@(42)" PageSize="@(10)" />
```

## API Reference

### MdPaginator Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Page` | `Signal<int>?` | `null` | Controlled 1-based page signal. |
| `DefaultPage` | `int` | `1` | Initial page when uncontrolled. |
| `TotalItems` | `int` | `0` | Total item count across all pages. |
| `PageSize` | `int` | `10` | Number of items per page. |
| `OnPageChange` | `Action<int>?` | `null` | Callback invoked when page changes. |
| `Label` | `string` | `"Pagination"` | Accessible nav landmark label. |

