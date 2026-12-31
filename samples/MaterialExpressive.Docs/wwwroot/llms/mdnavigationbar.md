# MdNavigationBar

> Material Design 3 Expressive mobile bottom navigation bar with active indicator pill and badge slot.

## Install

```bash
dotnet nwui add @m3e/mdnavigationbar
```

- **Registry ID:** `mdnavigationbar`
- **Live Demo:** https://systemad.github.io/material-expressive/mdnavigationbar
- **Files:** `MdNavigationBar.nwui`, `MdNavigationBarItem.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Bottom navigation with pill indicator & badges

```nwui
<MdNavigationBar Value="@active">
    <MdNavigationBarItem Value="home" Label="Home">
        <Icon><Icon Of="@Lucide.House" /></Icon>
    </MdNavigationBarItem>
    <MdNavigationBarItem Value="inbox" Label="Inbox">
        <Icon><Icon Of="@Lucide.Inbox" /></Icon>
        <Badge><MdBadge Count="@(4)" /></Badge>
    </MdNavigationBarItem>
</MdNavigationBar>
```

## API Reference

### MdNavigationBar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<string?>?` | `null` | Controlled active destination value. |
| `DefaultValue` | `string?` | `null` | Initial destination when uncontrolled. |
| `OnValueChange` | `Action<string?>?` | `null` | Invoked when destination changes. |
| `Label` | `string` | `"Navigation"` | Accessible nav landmark label. |

### MdNavigationBarItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `string` | `""` | Unique destination identifier. |
| `Label` | `string` | `""` | Visible destination label. |
| `Icon` | `Slot?` | `null` | Destination icon slot. |
| `Badge` | `Slot?` | `null` | Optional MdBadge anchored over the icon. |
| `Disabled` | `bool` | `false` | Disables interaction. |
| `OnClick` | `Action?` | `null` | Optional click handler. |

