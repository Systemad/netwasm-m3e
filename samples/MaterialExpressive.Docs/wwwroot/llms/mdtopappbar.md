# MdTopAppBar

> Material Design 3 Expressive top app bar with small, center-aligned, medium, and large layouts and scrolled tonal elevation.

## Install

```bash
dotnet nwui add @m3e/mdtopappbar
```

- **Registry ID:** `mdtopappbar`
- **Live Demo:** https://systemad.github.io/material-expressive/mdtopappbar
- **Files:** `MdTopAppBar.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Traditional web navbar (brand, links & actions)

```nwui
<MdTopAppBar Title="MaterialExpressive" Sticky="@(true)" Bordered="@(true)">
    <template slot="Leading">
        <MdAvatar Size="sm" Tone="primary"><Icon Of="@Lucide.Sparkles" class="size-4" /></MdAvatar>
    </template>
    <template slot="Navigation">
        <MdButton Variant="text" Size="xs" Href="/docs">Docs</MdButton>
        <MdButton Variant="text" Size="xs" Href="/components">Components</MdButton>
        <MdButton Variant="text" Size="xs" Href="/themes">Themes</MdButton>
    </template>
    <template slot="Trailing">
        <MdIconButton Variant="tonal" Size="sm" aria-label="Toggle theme"><Icon Of="@Lucide.Sun" /></MdIconButton>
        <MdIconButton Variant="tonal" Size="sm" aria-label="Source code"><Icon Of="@Lucide.Code" /></MdIconButton>
        <MdButton Variant="outlined" Size="xs">Sign out</MdButton>
    </template>
</MdTopAppBar>
```

### Small & center-aligned

```nwui
<MdTopAppBar Variant="small" Title="Inbox" Scrolled="@(new Prop<bool>(() => scrolled.Value))">
    <template slot="Leading"><MdIconButton Variant="standard" aria-label="Menu"><Icon Of="@Lucide.Menu" /></MdIconButton></template>
    <template slot="Trailing"><MdIconButton Variant="standard" aria-label="Search"><Icon Of="@Lucide.Search" /></MdIconButton></template>
</MdTopAppBar>
```

### Medium & large

```nwui
<MdTopAppBar Variant="medium" Title="Library" Subtitle="24 playlists" Scrolled="@(true)" />
<MdTopAppBar Variant="large" Title="Release Notes" Subtitle="MaterialExpressive" />
```

## API Reference

### MdTopAppBar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"small"` | Layout style: small, center-aligned, medium, or large. |
| `Scrolled` | `bool` | `false` | Applies surface-container tone and level-1 shadow. |
| `Sticky` | `bool` | `false` | Pins the header with sticky top-0 z-40 and backdrop blur. |
| `Bordered` | `bool` | `false` | Adds a subtle bottom outline-variant border. |
| `Floating` | `bool` | `false` | Renders as a rounded floating pill navbar with soft elevation. |
| `Title` | `string` | `""` | Primary bar headline text. |
| `Subtitle` | `string` | `""` | Optional supporting subtitle. |
| `Leading` | `Slot?` | `null` | Leading brand logo or navigation control (menu or back button). |
| `Navigation` | `Slot?` | `null` | Traditional desktop navigation links slot (e.g. text buttons or anchor links). |
| `Trailing` | `Slot?` | `null` | Trailing action buttons, icon buttons, or avatar. |
| `ChildContent` | `Slot?` | `null` | Custom headline content overriding Title/Subtitle. |

