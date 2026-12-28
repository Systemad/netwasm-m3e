# MdTopAppBar

> Material Design 3 Expressive top app bar with small, center-aligned, medium, and large layouts and scrolled tonal elevation.

## Install

```bash
dotnet nwui add @m3e/mdtopappbar
```

- **Registry ID:** `mdtopappbar`
- **Live Demo:** https://systemad.github.io/netwasm-m3e/mdtopappbar
- **Files:** `MdTopAppBar.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Small & center-aligned

```nwui
<MdTopAppBar Variant="small" Title="Inbox" Scrolled="@scrolled.Value">
    <Leading><MdIconButton Variant="standard" aria-label="Menu"><Icon Of="@Lucide.Menu" /></MdIconButton></Leading>
    <Trailing><MdIconButton Variant="standard" aria-label="Search"><Icon Of="@Lucide.Search" /></MdIconButton></Trailing>
</MdTopAppBar>
```

### Medium & large

```nwui
<MdTopAppBar Variant="medium" Title="Library" Subtitle="24 playlists" Scrolled="@(true)" />
<MdTopAppBar Variant="large" Title="Release Notes" Subtitle="NetWasm M3E" />
```

## API Reference

### MdTopAppBar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"small"` | Layout style: small, center-aligned, medium, or large. |
| `Scrolled` | `bool` | `false` | Applies surface-container tone and level-1 shadow. |
| `Title` | `string` | `""` | Primary bar headline text. |
| `Subtitle` | `string` | `""` | Optional supporting subtitle. |
| `Leading` | `Slot?` | `null` | Leading navigation control (menu or back button). |
| `Trailing` | `Slot?` | `null` | Trailing action buttons or avatar. |
| `ChildContent` | `Slot?` | `null` | Custom headline content overriding Title/Subtitle. |

