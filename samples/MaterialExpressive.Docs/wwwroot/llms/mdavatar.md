# MdAvatar

> Material Design 3 avatar with image error fallback and primary, secondary, and tertiary tonal containers.

## Install

```bash
dotnet nwui add @m3e/mdavatar
```

- **Registry ID:** `mdavatar`
- **Live Demo:** https://systemad.github.io/material-expressive/mdavatar
- **Files:** `MdAvatar.nwui`, `MdAvatarGroup.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Sizes (sm, default, lg) & tonal containers

```nwui
<MdAvatar Size="sm" Tone="primary" Fallback="AL" />
<MdAvatar Size="default" Tone="secondary" Fallback="MK" />
<MdAvatar Size="lg" Tone="tertiary" Fallback="SR" />
```

### Overlapping avatar group (normal & dense) & badge

```nwui
<MdAvatarGroup>
    <MdAvatar Tone="primary" Fallback="AL" />
    <MdAvatar Tone="secondary" Fallback="MK" />
    <MdAvatar Tone="tertiary" Fallback="SR" />
</MdAvatarGroup>

<MdAvatarGroup Dense="@(true)">
    <MdAvatar Tone="primary" Fallback="AL" />
    <MdAvatar Tone="secondary" Fallback="MK" />
    <MdAvatar Tone="tertiary" Fallback="SR" />
</MdAvatarGroup>
```

## API Reference

### MdAvatar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Src` | `string?` | `null` | Optional image URL. |
| `Alt` | `string?` | `null` | Accessible image alt text. |
| `Fallback` | `string?` | `null` | Initials or short label shown when Src is omitted. |
| `Size` | `string` | `"default"` | Avatar size: sm, default, or lg. |
| `Tone` | `string` | `"primary"` | Tonal container: primary, secondary, or tertiary. |

### MdAvatarGroup Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Dense` | `bool` | `false` | Tighter negative inline-start overlap (-ms-4 instead of -ms-2). |

