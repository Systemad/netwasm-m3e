# MdGrid

> Responsive typed CSS grid layout wrapper (MdGrid and MdGridItem) with column counts, spans, gaps, and alignment.

## Install

```bash
dotnet nwui add @m3e/mdgrid
```

- **Registry ID:** `mdgrid`
- **Live Demo:** https://systemad.github.io/material-expressive/mdgrid
- **Files:** `MdGrid.nwui`, `MdGridItem.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Responsive columns

```nwui
<MdGrid Cols="@(1)" Sm="@(2)" Md="@(3)" Xl="@(4)" Gap="md">
    <MdSurface Tone="low" Outlined="@(true)">Column 1</MdSurface>
    <MdSurface Tone="low" Outlined="@(true)">Column 2</MdSurface>
    <MdSurface Tone="low" Outlined="@(true)">Column 3</MdSurface>
</MdGrid>
```

### Auto-fit responsive card grid (AutoFit + MinChildWidth)

```nwui
<MdGrid AutoFit="@(true)" MinChildWidth="180px" Gap="md">
    <MdCard Variant="elevated" Shape="lg">Card 1</MdCard>
    <MdCard Variant="elevated" Shape="lg">Card 2</MdCard>
    <MdCard Variant="elevated" Shape="lg">Card 3</MdCard>
</MdGrid>
```

### Asymmetric spans & full-width header

```nwui
<MdGrid Cols="@(1)" Md="@(12)" Gap="md">
    <MdGridItem Full="@(true)">
        <MdSurface Tone="primary">Full-width header</MdSurface>
    </MdGridItem>
    <MdGridItem MdColSpan="@(8)">
        <MdSurface Tone="default" Expand="@(true)">Main content</MdSurface>
    </MdGridItem>
    <MdGridItem MdColSpan="@(4)">
        <MdSurface Tone="high" Expand="@(true)">Sidebar</MdSurface>
    </MdGridItem>
</MdGrid>
```

### Item alignment & justification

```nwui
<MdGrid Cols="@(3)" Gap="md" Align="center" Justify="center">
    <MdBadge Variant="primary" Label="Centered 1" />
    <MdBadge Variant="secondary" Label="Centered 2" />
    <MdBadge Variant="tertiary" Label="Centered 3" />
</MdGrid>
```

## API Reference

### MdGrid Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Cols` | `int` | `1` | Base column count (1..12). |
| `Sm` | `int?` | `null` | Columns at sm breakpoint (1..12). |
| `Md` | `int?` | `null` | Columns at md breakpoint (1..12). |
| `Lg` | `int?` | `null` | Columns at lg breakpoint (1..12). |
| `Xl` | `int?` | `null` | Columns at xl breakpoint (1..12). |
| `AutoFit` | `bool` | `false` | Uses CSS repeat(auto-fit, minmax(min(100%, MinChildWidth), 1fr)) for breakpoint-free responsive grids. |
| `MinChildWidth` | `string` | `"220px"` | Minimum track width when AutoFit is true (e.g. "180px", "16rem"). |
| `Gap` | `string` | `"md"` | Grid gap: none, xs, sm, md, lg, xl. |
| `Align` | `string` | `"stretch"` | Cross-axis alignment: start, center, end, stretch. |
| `Justify` | `string` | `"stretch"` | Inline-axis item justification: start, center, end, stretch. |
| `Padding` | `string?` | `null` | Optional M3 4dp padding: none, xs, sm, md, lg, xl. |

### MdGridItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `ColSpan` | `int?` | `null` | Base column span (1..12). |
| `SmColSpan` | `int?` | `null` | Column span at sm breakpoint (1..12). |
| `MdColSpan` | `int?` | `null` | Column span at md breakpoint (1..12). |
| `LgColSpan` | `int?` | `null` | Column span at lg breakpoint (1..12). |
| `XlColSpan` | `int?` | `null` | Column span at xl breakpoint (1..12). |
| `RowSpan` | `int?` | `null` | Row span (1..6). |
| `Full` | `bool` | `false` | Spans all columns (col-span-full). |

