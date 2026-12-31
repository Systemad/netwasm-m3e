# MdFloatingNavBar

> Material Design 3 Expressive floating pill navigation bar for mobile with standard/vibrant tones, icon-only or active-expanding labels, and detached companion action/search slot.

## Install

```bash
dotnet nwui add @m3e/mdfloatingnavbar
```

- **Registry ID:** `mdfloatingnavbar`
- **Live Demo:** https://systemad.github.io/material-expressive/mdfloatingnavbar
- **Files:** `MdFloatingNavBarContext.cs`, `MdFloatingNavBar.nwui`, `MdFloatingNavBarItem.nwui`, `MdFloatingNavBarAction.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Expressive Shape Toolbar (morphing & spinning shapes)

```nwui
<MdFloatingNavBar Value="@tab" Variant="shape" Shape="mix" Spin="@(true)">
    <MdFloatingNavBarItem Value="home" Label="Home">
        <template slot="Icon"><Icon Of="@Lucide.House" /></template>
    </MdFloatingNavBarItem>
    <MdFloatingNavBarItem Value="explore" Label="Explore">
        <template slot="Icon"><Icon Of="@Lucide.Compass" /></template>
    </MdFloatingNavBarItem>
    <MdFloatingNavBarItem Value="favorites" Label="Favorites">
        <template slot="Icon"><Icon Of="@Lucide.Heart" /></template>
    </MdFloatingNavBarItem>
</MdFloatingNavBar>
```

### Connected Button Group & Glow variants

```nwui
<MdFloatingNavBar Value="@groupTab" Variant="group" LabelMode="none">
    <MdFloatingNavBarItem Value="home" Label="Home"><template slot="Icon"><Icon Of="@Lucide.House" /></template></MdFloatingNavBarItem>
    <MdFloatingNavBarItem Value="search" Label="Search"><template slot="Icon"><Icon Of="@Lucide.Search" /></template></MdFloatingNavBarItem>
    <MdFloatingNavBarItem Value="profile" Label="Profile"><template slot="Icon"><Icon Of="@Lucide.User" /></template></MdFloatingNavBarItem>
</MdFloatingNavBar>

<MdFloatingNavBar Value="@glowTab" Variant="glow" Tone="soft" LabelMode="active">
    ...
</MdFloatingNavBar>
```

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

### Essentials icon-only + detached Search companion & Folded mode

```nwui
<MdFloatingNavBar Value="@tab" Folded="@folded" LabelMode="none" MobileOnly="@(true)" Floating="@(true)">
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
        <MdFloatingNavBarAction Shape="rounded" Variant="tertiary" aria-label="Compose">
            <Icon Of="@Lucide.Plus" />
        </MdFloatingNavBarAction>
    </template>
</MdFloatingNavBar>
```

### Desktop Vertical Floating Rail (pill, shape & group)

```nwui
<MdFloatingNavBar Value="@tab" Orientation="vertical" Variant="shape" Floating="@(true)" Position="start">
    <MdFloatingNavBarItem Value="home" Label="Home"><template slot="Icon"><Icon Of="@Lucide.House" /></template></MdFloatingNavBarItem>
    <MdFloatingNavBarItem Value="explore" Label="Explore"><template slot="Icon"><Icon Of="@Lucide.Compass" /></template></MdFloatingNavBarItem>
</MdFloatingNavBar>
```

### Custom Width (desktop top bar / full-width)

```nwui
<MdFloatingNavBar Value="@tab" Width="460px" LabelMode="always" Position="top" Floating="@(true)">
    ...
</MdFloatingNavBar>
<MdFloatingNavBar Value="@tab" Variant="group" Width="100%" LabelMode="always">
    ...
</MdFloatingNavBar>
```

### Live viewport floating preview (bottom, top, start, end)

```nwui
<MdFloatingNavBar Value="@tab" Variant="shape" Floating="@(true)" Position="bottom">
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
| `Variant` | `string` | `"pill"` | Bar style: pill (traveling pill), shape (morphing/spinning M3E shapes), group (connected stretching tiles), or glow (tonal accent halo). |
| `Orientation` | `string` | `"horizontal"` | Layout axis: horizontal or vertical (auto-vertical when Position is start/end). |
| `Position` | `string` | `"bottom"` | Viewport anchor when Floating is true: bottom, top, start, or end. |
| `Width` | `string?` | `null` | Optional CSS width for horizontal bars (e.g. "460px", "100%", "32rem"); distributes items evenly. |
| `Shape` | `string` | `"mix"` | Indicator shape when Variant="shape": mix, cookie, flower, clover, sun, square, or circle. |
| `Spin` | `bool` | `true` | Rotates the traveling M3E shape smoothly as it moves between tabs. |
| `Folded` | `bool` | `false` | Collapses inactive tabs down to just the active tab pill (for scroll-collapse). |
| `Tone` | `string` | `"standard"` | Container palette: standard (surface-container-high), soft (subtle translucent container), or vibrant (primary-container). |
| `LabelMode` | `string` | `"active"` | Label visibility: active (expands on active item), always (Pixel style), or none (icon-only). |
| `ActiveIconOnly` | `bool` | `false` | When true with LabelMode="always", hides icons on inactive items. |
| `Floating` | `bool` | `false` | Pins the bar to fixed bottom-4 inset-x-0 z-40 over page content. |
| `MobileOnly` | `bool` | `false` | Applies md:hidden so the bar only renders on mobile viewports. |
| `Label` | `string` | `"Floating navigation"` | Accessible aria-label for the <nav> landmark. |
| `Companion` | `Slot?` | `null` | Optional detached companion button/FAB/search rendered beside the floating pill. |

### MdFloatingNavBarItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `string` | `""` | Unique destination key. |
| `Label` | `string` | `""` | Visible text label (and aria-label in icon-only mode). |
| `Icon` | `Slot?` | `null` | Leading/center icon slot (<template slot="Icon">). Automatically fills when active. |
| `BadgeCount` | `int?` | `null` | Optional numeric badge on the icon. |
| `BadgeDot` | `bool` | `false` | Optional small indicator dot on the icon. |
| `Disabled` | `bool` | `false` | Disables interaction at 38% opacity. |

### MdFloatingNavBarAction Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Shape` | `string` | `"round"` | Button shape: round (circle, morphs to squircle on active/press) or rounded (squircle). |
| `Size` | `string` | `"lg"` | Button size: sm (44px), md (52px), or lg (60px, matches bar height). |
| `Variant` | `string` | `"surface"` | Color token: surface (matches navbar), primary, secondary, tertiary, or filled. |
| `Selected` | `bool` | `false` | Toggled/active state (morphs shape and applies secondary-container tint). |
| `Toggleable` | `bool` | `false` | Emits aria-pressed for toggle actions like Search. |
| `Disabled` | `bool` | `false` | Disables interaction at 38% opacity. |
| `OnClick` | `Action?` | `null` | Click callback. |

