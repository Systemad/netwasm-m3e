# MdAlert

> Material Design 3 Expressive inline tonal alert banner with optional icon, title, actions, and dismiss affordance.

## Install

```bash
dotnet nwui add @m3e/mdalert
```

- **Registry ID:** `mdalert`
- **Live Demo:** https://systemad.github.io/material-expressive/mdalert
- **Files:** `MdAlert.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### M3 tonal alert variants

```nwui
<MdAlert Variant="primary" Title="Update available" Dismissible="@(true)">
    <template slot="Icon"><Icon Of="@Lucide.Sparkles" /></template>
    New M3E components are ready to install.
    <template slot="Actions">
        <MdButton Variant="filled" Size="xs">View changelog</MdButton>
    </template>
</MdAlert>
```

## API Reference

### MdAlert Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"info"` | M3 tonal role: info (secondary-container), primary, tertiary, error, surface. |
| `Title` | `string?` | `null` | Optional bold alert heading. |
| `Icon` | `Slot?` | `null` | Optional leading icon slot (<template slot="Icon">). |
| `Actions` | `Slot?` | `null` | Optional bottom action buttons (<template slot="Actions">). |
| `Dismissible` | `bool` | `false` | Shows a close button that hides the alert and invokes OnDismiss. |

