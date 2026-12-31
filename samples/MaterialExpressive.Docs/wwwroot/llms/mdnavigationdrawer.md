# MdNavigationDrawer

> Material Design 3 Expressive modal navigation drawer powered by NwUi.Primitives native dialog.

## Install

```bash
dotnet nwui add @m3e/mdnavigationdrawer
```

- **Registry ID:** `mdnavigationdrawer`
- **Live Demo:** https://systemad.github.io/material-expressive/mdnavigationdrawer
- **Files:** `MdNavigationDrawer.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdbutton`

## Examples

### Modal navigation drawer (NwUi.Primitives)

```nwui
<MdNavigationDrawer Open="@open">
    <MdNavigationDrawerTrigger>Open drawer</MdNavigationDrawerTrigger>
    <MdNavigationDrawerContent>
        <MdNavigationDrawerHeader>
            <MdNavigationDrawerTitle>Mailboxes</MdNavigationDrawerTitle>
            <MdNavigationDrawerClose>Close</MdNavigationDrawerClose>
        </MdNavigationDrawerHeader>
        <MdNavigationDrawerItem Active="@(true)">Inbox</MdNavigationDrawerItem>
    </MdNavigationDrawerContent>
</MdNavigationDrawer>
```

## API Reference

### MdNavigationDrawer Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Open` | `Signal<bool>?` | `null` | Controlled open state signal. |
| `DefaultOpen` | `bool` | `false` | Initial open state when uncontrolled. |
| `Content.Side` | `string` | `"start"` | Edge to slide in from: start or end (RTL-aware). |
| `Content.CloseOnBackdrop` | `Prop<bool>` | `true` | Closes drawer when clicking outside. |
| `Item.Active` | `Prop<bool>` | `false` | Applies secondary-container pill highlight. |

