# MdList

> Material Design 3 list container and list item with headline, supporting text, leading, and trailing slots.

## Install

```bash
dotnet nwui add @m3e/mdlist
```

- **Registry ID:** `mdlist`
- **Live Demo:** https://systemad.github.io/material-expressive/mdlist
- **Files:** `MdList.nwui`, `MdListItem.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Segmented action list (M3 Expressive)

```nwui
<MdList Variant="segmented">
    <MdListItem Headline="Account profile" Interactive="@(true)" Selected="@(true)" />
    <MdListItem Headline="Notifications" Interactive="@(true)" />
    <MdListItem Headline="Appearance" Interactive="@(true)" />
</MdList>
```

### Standard settings list with inset dividers

```nwui
<MdList>
    <MdListItem Headline="Dynamic Color" SupportingText="9 official M3 algorithms" Interactive="@(true)">
        <template slot="Leading"><Icon Of="@Lucide.Palette" /></template>
        <template slot="Trailing"><MdBadge Variant="primary" Label="New" /></template>
    </MdListItem>
    <MdDivider Inset="@(true)" />
    <MdListItem Headline="Expressive Motion" SupportingText="Spatial and effects spring curves">
        <template slot="Leading"><Icon Of="@Lucide.Sparkles" /></template>
        <template slot="Trailing"><MdSwitch DefaultChecked="@(true)" aria-label="Motion" /></template>
    </MdListItem>
</MdList>
```

### Contacts list with overline & avatars

```nwui
<MdList Variant="segmented">
    <MdListItem Overline="Design" Headline="Maya Patel" SupportingText="Design review at 14:00" Interactive="@(true)">
        <template slot="Leading"><MdAvatar Fallback="MP" Tone="primary" Size="sm" /></template>
    </MdListItem>
</MdList>
```

## API Reference

### MdList & MdListItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `List.Variant` | `string` | `"standard"` | Appearance: standard (unified card) or segmented (M3E separated cards with corner morphing). |
| `Overline` | `string?` | `null` | Optional uppercase category label above the headline. |
| `Headline` | `string?` | `null` | Primary item headline text. |
| `SupportingText` | `string?` | `null` | Optional secondary supporting text. |
| `Interactive` | `bool` | `false` | Enables hover/active state layers and click handling. |
| `Selected` | `bool` | `false` | Applies M3 secondary-container highlight and rounded-m3-lg morph. |
| `Disabled` | `bool` | `false` | Disables interaction and dims row. |
| `Leading / Trailing` | `Slot?` | `null` | Leading icon/avatar and trailing badge, switch, checkbox, or chevron. |
| `OnClick` | `Action?` | `null` | Click callback when Interactive is true. |

