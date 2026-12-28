# MdFloatingNavBar

> Material Design 3 Expressive floating pill navigation bar for mobile with standard/vibrant tones, icon-only or active-expanding labels, and detached companion action/search slot.

## Install

```bash
dotnet nwui add @m3e/mdfloatingnavbar
```

- **Registry ID:** `mdfloatingnavbar`
- **Live Demo:** https://systemad.github.io/netwasm-m3e/mdfloatingnavbar
- **Files:** `MdFloatingNavBarContext.cs`, `MdFloatingNavBar.nwui`, `MdFloatingNavBarItem.nwui`, `MdFloatingNavBarAction.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Floating pill tabs (traveling indicator)

```nwui
<MdFloatingNavBar Value="@tab" LabelMode="always" ActiveIconOnly="@(true)">
    <MdFloatingNavBarItem Value="style" Label="Style">
        <template slot="Icon"><Icon Of="@Lucide.Clock" /></template>
    </MdFloatingNavBarItem>
    <MdFloatingNavBarItem Value="colour" Label="Colour">
        <template slot="Icon"><Icon Of="@Lucide.Palette" /></template>
    </MdFloatingNavBarItem>
    <MdFloatingNavBarItem Value="size" Label="Size">
        <template slot="Icon"><Icon Of="@Lucide.Maximize2" /></template>
    </MdFloatingNavBarItem>
</MdFloatingNavBar>
```

### Essentials icon-only + detached Search companion

```nwui
<MdFloatingNavBar Value="@tab" LabelMode="none" MobileOnly="@(true)" Floating="@(true)">
    <MdFloatingNavBarItem Value="home" Label="Home">
        <template slot="Icon"><Icon Of="@Lucide.House" /></template>
    </MdFloatingNavBarItem>
    <MdFloatingNavBarItem Value="widgets" Label="Widgets" BadgeDot="@(true)">
        <template slot="Icon"><Icon Of="@Lucide.LayoutGrid" /></template>
    </MdFloatingNavBarItem>
    <template slot="Companion">
        <MdFloatingNavBarAction Shape="round" Variant="surface" Toggleable="@(true)" Selected="@searchOpen" aria-label="Toggle search" OnClick="@ToggleSearch">
            <Icon Of="@Lucide.Search" />
        </MdFloatingNavBarAction>
    </template>
</MdFloatingNavBar>
```

### Active-expanding labels & Vibrant tone

```nwui
<MdFloatingNavBar Value="@tab" LabelMode="active" Tone="vibrant">
    <MdFloatingNavBarItem Value="inbox" Label="Inbox">
        <template slot="Icon"><Icon Of="@Lucide.Inbox" /></template>
    </MdFloatingNavBarItem>
    <template slot="Companion">
        <MdFab Variant="primary" Size="md" aria-label="Compose"><Icon Of="@Lucide.Plus" /></MdFab>
    </template>
</MdFloatingNavBar>
```

### Live bottom-floating viewport preview

```nwui
<MdFloatingNavBar Value="@tab" Floating="@(true)" MobileOnly="@(true)" LabelMode="active">
    ...
</MdFloatingNavBar>
```

## API Reference

### MdFloatingNavBar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<string>?` | `null` | Controlled active item value. |
| `DefaultValue` | `string` | `""` | Initial active value when uncontrolled. |
| `OnValueChange` | `Action<string>?` | `null` | Callback when the active destination changes. |
| `Tone` | `string` | `"standard"` | Container palette: standard (surface-container-high) or vibrant (primary-container). |
| `LabelMode` | `string` | `"active"` | Label visibility: active (expands on active item), always (Pixel style), or none (icon-only). |
| `ActiveIconOnly` | `bool` | `false` | When true with LabelMode="always", hides icons on inactive items (Pixel style). |
| `Floating` | `bool` | `false` | Pins the bar to fixed bottom-4 inset-x-0 z-40 over page content. |
| `MobileOnly` | `bool` | `false` | Applies md:hidden so the bar only renders on mobile viewports. |
| `Label` | `string` | `"Floating navigation"` | Accessible aria-label for the <nav> landmark. |
| `Companion` | `Slot?` | `null` | Optional detached companion button/FAB/search rendered beside the floating pill. |

### MdFloatingNavBarItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `string` | `""` | Unique destination key. |
| `Label` | `string` | `""` | Visible text label (and aria-label in icon-only mode). |
| `Icon` | `Slot?` | `null` | Leading/center icon slot (<template slot="Icon">). |
| `BadgeCount` | `int?` | `null` | Optional numeric badge on the icon. |
| `BadgeDot` | `bool` | `false` | Optional small indicator dot on the icon. |
| `Disabled` | `bool` | `false` | Disables interaction at 38% opacity. |

### MdFloatingNavBarAction Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Shape` | `string` | `"round"` | Button shape: round (circle, morphs to squircle on active/press) or rounded (squircle). |
| `Variant` | `string` | `"surface"` | Color token: surface (matches navbar), primary, secondary, tertiary, or filled. |
| `Selected` | `bool` | `false` | Toggled/active state (morphs shape and applies secondary-container tint). |
| `Toggleable` | `bool` | `false` | Emits aria-pressed for toggle actions like Search. |
| `Disabled` | `bool` | `false` | Disables interaction at 38% opacity. |
| `OnClick` | `Action?` | `null` | Click callback. |

