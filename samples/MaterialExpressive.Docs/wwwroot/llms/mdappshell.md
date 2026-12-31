# MdAppShell

> Material Design 3 adaptive application shell composing TopBar, NavigationRail, NavigationBar, Main content, and FAB slots.

## Install

```bash
dotnet nwui add @m3e/mdappshell
```

- **Registry ID:** `mdappshell`
- **Live Demo:** https://systemad.github.io/material-expressive/mdappshell
- **Files:** `MdAppShell.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Adaptive layout (Rail on md+, BottomBar on mobile)

```nwui
<MdAppShell>
    <TopBar><MdTopAppBar Title="Overview" /></TopBar>
    <Rail><MdNavigationRail Value="@section">...</MdNavigationRail></Rail>
    <BottomBar><MdNavigationBar Value="@section">...</MdNavigationBar></BottomBar>
    <Fab><MdFab aria-label="New"><Icon Of="@Lucide.Plus" /></MdFab></Fab>
    <ChildContent>...</ChildContent>
</MdAppShell>
```

## API Reference

### MdAppShell Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Contained` | `bool` | `false` | Renders inside a bounded container instead of full viewport. |
| `TopBar` | `Slot?` | `null` | Sticky top app bar slot. |
| `Rail` | `Slot?` | `null` | Desktop/tablet navigation rail (hidden below md). |
| `BottomBar` | `Slot?` | `null` | Mobile bottom navigation bar (hidden from md up). |
| `Fab` | `Slot?` | `null` | Floating action button anchored at inline-end bottom. |
| `ChildContent` | `Slot?` | `null` | Main scrollable page content. |

