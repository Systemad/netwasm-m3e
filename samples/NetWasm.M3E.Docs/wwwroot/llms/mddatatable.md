# MdDataTable

> Material Design 3 typed data table with sorting, filtering, and pagination powered by MdPaginator.

## Install

```bash
dotnet nwui add @m3e/mddatatable
```

- **Registry ID:** `mddatatable`
- **Live Demo:** https://systemad.github.io/netwasm-m3e/mddatatable
- **Files:** `MdDataTable.cs`
- **NuGet Dependencies:** `NwUi`
- **Registry Dependencies:** `mdpaginator`

## Examples

### Sortable, filterable & paginated data table

```nwui
<MdDataTable TItem="ComponentEntry" Items="@Entries" Columns="@Cols" Filterable="@(true)" PageSize="@(4)" />
```

## API Reference

### MdDataTable<TItem> Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Items` | `IReadOnlyList<TItem>` | `Empty` | Data rows to display. |
| `Columns` | `IReadOnlyList<MdDataColumn<TItem>>` | `Empty` | Column definitions (Key, Header, Value, SortBy). |
| `Filterable` | `bool` | `false` | Shows pill search filter above the table. |
| `PageSize` | `int` | `5` | Rows per page passed to MdPaginator. |
| `EmptyText` | `string` | `"No matching rows."` | Fallback message when filter yields no rows. |

