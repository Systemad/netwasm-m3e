# MdMenu

> Material Design 3 Expressive menu powered by NwUi.Primitives Menu with standard and vibrant tonal surfaces.

## Install

```bash
dotnet nwui add @m3e/mdmenu
```

- **Registry ID:** `mdmenu`
- **Live Demo:** https://systemad.github.io/material-expressive/mdmenu
- **Files:** `MdMenu.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdbutton`

## Examples

### Standard & vibrant menus (NwUi.Primitives)

```nwui
<MdMenu>
    <MdMenuTrigger Variant="tonal">Actions</MdMenuTrigger>
    <MdMenuContent>
        <MdMenuLabel>Document</MdMenuLabel>
        <MdMenuItem OnSelect="@(_ => lastAction.Value = "Edit")">
            <Icon Of="@Lucide.Pencil" /><span>Edit</span>
        </MdMenuItem>
        <MdMenuItem OnSelect="@(_ => lastAction.Value = "Share")">
            <Icon Of="@Lucide.Share2" /><span>Share</span>
        </MdMenuItem>
        <MdMenuSeparator />
        <MdMenuItem OnSelect="@(_ => lastAction.Value = "Download")">
            <Icon Of="@Lucide.Download" /><span>Download</span>
        </MdMenuItem>
    </MdMenuContent>
</MdMenu>

<MdMenu>
    <MdMenuTrigger Variant="outlined">Vibrant menu</MdMenuTrigger>
    <MdMenuContent Variant="vibrant">
        <MdMenuItem OnSelect="@(_ => lastAction.Value = "Expressive")">
            <Icon Of="@Lucide.Sparkles" /><span>Expressive</span>
        </MdMenuItem>
        <MdMenuItem OnSelect="@(_ => lastAction.Value = "Save preset")">
            <Icon Of="@Lucide.Bookmark" /><span>Save preset</span>
        </MdMenuItem>
    </MdMenuContent>
</MdMenu>
<span>Last action: @(lastAction.Value)</span>
```

## API Reference

### MdMenu Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Open` | `Signal<bool>?` | `null` | Controlled open state signal. |
| `DefaultOpen` | `bool` | `false` | Initial open state when uncontrolled. |
| `Content.Variant` | `string` | `"standard"` | Surface tone: standard (surface-container) or vibrant (tertiary-container). |
| `Content.Side / Align` | `string` | `"bottom" / "start"` | Popover placement relative to trigger. |
| `Item.OnSelect` | `Action<MenuSelectEventArgs>?` | `null` | Callback when item is chosen. |

