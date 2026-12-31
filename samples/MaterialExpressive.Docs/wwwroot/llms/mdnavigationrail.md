# MdNavigationRail

> Material Design 3 Expressive desktop/tablet navigation rail supporting collapsed and expanded states with header and footer slots.

## Install

```bash
dotnet nwui add @m3e/mdnavigationrail
```

- **Registry ID:** `mdnavigationrail`
- **Live Demo:** https://systemad.github.io/material-expressive/mdnavigationrail
- **Files:** `MdNavigationRail.nwui`, `MdNavigationRailItem.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Collapsed & expanded rail

```nwui
<MdNavigationRail Value="@active" Expanded="@expanded.Value">
    <Header>
        <MdIconButton Variant="standard" OnClick="@(() => expanded.Value = !expanded.Value)">
            <Icon Of="@Lucide.Menu" />
        </MdIconButton>
    </Header>
    <ChildContent>
        <MdNavigationRailItem Value="mail" Label="Mail">
            <Icon><Icon Of="@Lucide.Mail" /></Icon>
        </MdNavigationRailItem>
    </ChildContent>
</MdNavigationRail>
```

## API Reference

### MdNavigationRail Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Expanded` | `bool` | `false` | Switches between 80dp collapsed and 224dp expanded rail. |
| `Value` | `Signal<string?>?` | `null` | Controlled active destination value. |
| `DefaultValue` | `string?` | `null` | Initial destination when uncontrolled. |
| `OnValueChange` | `Action<string?>?` | `null` | Invoked when destination changes. |
| `Header` | `Slot?` | `null` | Top slot for menu toggle and FAB. |
| `Footer` | `Slot?` | `null` | Bottom-pinned utility slot. |
| `Label` | `string` | `"Navigation rail"` | Accessible nav landmark label. |

### MdNavigationRailItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `string` | `""` | Unique destination identifier. |
| `Label` | `string` | `""` | Visible destination label. |
| `Icon` | `Slot?` | `null` | Destination icon slot. |
| `Badge` | `Slot?` | `null` | Optional MdBadge. |
| `Disabled` | `bool` | `false` | Disables interaction. |
| `OnClick` | `Action?` | `null` | Optional click handler. |

