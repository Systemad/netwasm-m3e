# MdTable

> Material Design 3 basic data table with composable header, body, row, cell, and caption parts.

## Install

```bash
dotnet nwui add @m3e/mdtable
```

- **Registry ID:** `mdtable`
- **Live Demo:** https://systemad.github.io/material-expressive/mdtable
- **Files:** `MdTable.nwui`, `MdTableHeader.nwui`, `MdTableBody.nwui`, `MdTableRow.nwui`, `MdTableHead.nwui`, `MdTableCell.nwui`, `MdTableCaption.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Basic M3 data table

```nwui
<MdTable>
    <MdTableHeader>
        <MdTableRow>
            <MdTableHead>Token</MdTableHead>
            <MdTableHead>Role</MdTableHead>
        </MdTableRow>
    </MdTableHeader>
    <MdTableBody>
        <MdTableRow Selected="@(true)">
            <MdTableCell>--m3-surface</MdTableCell>
            <MdTableCell>Base page canvas</MdTableCell>
        </MdTableRow>
    </MdTableBody>
</MdTable>
```

## API Reference

### MdTable Parts & Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `MdTable` | `Component` | `—` | Scrollable rounded-m3-md container and semantic <table>. |
| `MdTableHeader` | `Component` | `—` | <thead> styled with surface-container-high. |
| `MdTableBody` | `Component` | `—` | <tbody> with outline-variant row dividers. |
| `MdTableRow.Selected` | `bool` | `false` | Highlights row with secondary-container tint. |
| `MdTableHead.Scope` | `string` | `"col"` | Accessible header cell scope attribute. |
| `MdTableCell` | `Component` | `—` | Standard padded <td> cell. |
| `MdTableCaption` | `Component` | `—` | Bottom-aligned <caption>. |

