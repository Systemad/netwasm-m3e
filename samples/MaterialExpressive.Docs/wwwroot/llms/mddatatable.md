# MdDataTable

> Material Design 3 typed data table with templated cells, avatars, status labels, row menus, sorting, filtering, pagination and virtualization.

## Install

```bash
dotnet nwui add @m3e/mddatatable
```

- **Registry ID:** `mddatatable`
- **Live Demo:** https://systemad.github.io/material-expressive/mddatatable
- **Files:** `MdDataTable.cs`
- **NuGet Dependencies:** `NwUi`
- **Registry Dependencies:** `mdpaginator`, `mdavatar`, `mdmenu`

## Examples

### Alphabetical & numeric sorting, filtering & pagination

```nwui
// Numeric SortBy + DefaultSortDescending + per-column Sortable:
var cols = new MdDataColumn<ComponentEntry>[]
{
    new() { Key = "name", Header = "Component", Value = x => x.Name },
    new() { Key = "props", Header = "Props", Value = x => x.PropsCount.ToString(), SortBy = x => x.PropsCount },
    new() { Key = "backing", Header = "Backing", Value = x => x.Backing, Sortable = false },
};

new MdDataTable<ComponentEntry>
{
    Items = Entries,
    Columns = cols,
    Filterable = true,
    PageSize = 5,
    DefaultSortKey = "props",
    DefaultSortDescending = true,
}
```

### Virtualized 500-row table (native TargetScroll, zero JS)

```nwui
// Windowed virtualization over 500+ rows (only ~15 DOM rows rendered at once):
new MdDataTable<MetricRow>
{
    Items = LargeDataset,
    Columns = MetricCols,
    Filterable = true,
    Virtualize = true,
    ViewportHeight = 320,
    RowHeight = 44,
    DefaultSortKey = "requests",
    DefaultSortDescending = true,
}
```

### Team members

```nwui
Columns = [
    MdDataColumn<Member>.Avatar("member", "Member", m => m.Name, m => m.Initials,
        filterBy: m => m.Name + " " + m.Email),
    MdDataColumn<Member>.Status("status", "Status", m => m.Status, m => m.Status == "Active"),
    new() { Key = "projects", Header = "Projects", CellClass = "tabular-nums",
        Value = m => m.Projects.ToString(), SortBy = m => m.Projects, Filterable = false },
    MdDataColumn<Member>.Actions(m => "Actions for " + m.Name, new(m => new MdMenuItem
    {
        ChildContent = new Slot("Show email"), OnSelect = _ => notice.Value = m.Email,
    })),
]
```

### Reactive items, row selection & controlled pagination

```nwui
// External reactive Items + RowSelected + controlled CurrentPage:
new MdDataTable<PlaylistRow>
{
    Items = new Prop<IReadOnlyList<PlaylistRow>>(FilteredPlaylists),
    CurrentPage = playlistPage,
    PageSize = 4,
    DefaultSortKey = "tracks",
    DefaultSortDescending = true,
    RowSelected = row => selectedIds.Value.Contains(row.Id),
    Columns = cols,
}
```

## API Reference

### Column templates and search

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Align` | `string` | `auto` | First column starts at the leading edge, others center. Override with start, center or end. |
| `CellTemplate` | `Slot<TItem>?` | `Value` | Render components for each visible row. Keep virtual rows within RowHeight. |
| `HeaderTemplate` | `Slot?` | `Header` | Non-interactive content inside the header. Include an accessible label. |
| `Filterable` | `bool` | `true` | Include column when table filtering is enabled. |
| `FilterBy` | `Func<TItem, string?>` | `Value` | Search text independent of display and SortBy. |

### MdDataTable<TItem> Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Items` | `Prop<IReadOnlyList<TItem>>` | `Empty` | Static or reactive data rows; updating preserves active sort state. |
| `MinWidthClass` | `string?` | `null` | Defaults to 11rem per column. Override with a width utility such as min-w-0. |
| `Columns` | `IReadOnlyList<MdDataColumn<TItem>>` | `Empty` | Column definitions (Key, Header, Value, SortBy, Sortable, Width, Align). |
| `RowSelected` | `Func<TItem, bool>?` | `null` | Reactive predicate highlighting matching rows with M3 tonal surface and data-selected. |
| `RowKey` | `Func<TItem, object>?` | `null` | Optional stable identity key selector across reactive Items refreshes. |
| `CurrentPage` | `Signal<int>?` | `null` | Optional controlled 1-based page signal (e.g. reset to 1 on external filter change). |
| `DefaultPage` | `int` | `1` | Initial 1-based page when CurrentPage is not provided. |
| `OnPageChange` | `Action<int>?` | `null` | Callback invoked whenever the active page changes. |
| `DefaultSortKey` | `string?` | `null` | Optional initial column key to sort by. |
| `DefaultSortDescending` | `bool` | `false` | Starts DefaultSortKey in descending order when true. |
| `Filterable` | `bool` | `false` | Shows pill search filter above the table. |
| `PaginatorLabel` | `string` | `Pagination` | Accessible name for the pagination landmark. |
| `PageSize` | `int` | `5` | Rows per page passed to MdPaginator when not virtualized. |
| `Virtualize` | `bool` | `false` | Enables zero-JS windowed row virtualization using native DomEvent.TargetScroll. |
| `ViewportHeight` | `int` | `320` | Scroll container height in px when Virtualize is true. |
| `RowHeight` | `int` | `44` | Row height in px used to calculate the virtual window. |
| `Overscan` | `int` | `4` | Buffer rows rendered above and below the visible viewport. |
| `EmptyText` | `string` | `"No matching rows."` | Fallback message when filter yields no rows. |

