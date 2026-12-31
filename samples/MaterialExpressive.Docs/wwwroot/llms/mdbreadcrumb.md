# MdBreadcrumb

> Material Design 3 semantic breadcrumb navigation trail (MdBreadcrumb and MdBreadcrumbItem) with RTL-safe chevron separators.

## Install

```bash
dotnet nwui add @m3e/mdbreadcrumb
```

- **Registry ID:** `mdbreadcrumb`
- **Live Demo:** https://systemad.github.io/material-expressive/mdbreadcrumb
- **Files:** `MdBreadcrumb.nwui`, `MdBreadcrumbItem.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Navigation trail with RTL-safe chevrons

```nwui
<MdBreadcrumb>
    <MdBreadcrumbItem Href="/">Home</MdBreadcrumbItem>
    <MdBreadcrumbItem Href="/mdcard">Components</MdBreadcrumbItem>
    <MdBreadcrumbItem Current="@(true)">Breadcrumb</MdBreadcrumbItem>
</MdBreadcrumb>
```

## API Reference

### MdBreadcrumbItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Href` | `string?` | `null` | Renders an anchor link when Current is false. |
| `OnClick` | `Action?` | `null` | Renders an interactive button crumb when Href is not set. |
| `Current` | `bool` | `false` | Marks the active page with aria-current="page" and hides trailing separator. |
| `ShowSeparator` | `bool` | `true` | Shows the trailing RTL-safe chevron separator. |

