# MdBadge

> Material Design 3 small dot and large count/label badge using M3 error, primary, secondary, and tertiary color roles.

## Install

```bash
dotnet nwui add @m3e/mdbadge
```

- **Registry ID:** `mdbadge`
- **Live Demo:** https://systemad.github.io/material-expressive/mdbadge
- **Files:** `MdBadge.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Sizes (sm, default, lg)

```nwui
<MdBadge Dot="@(true)" Size="sm" />
<MdBadge Dot="@(true)" Size="lg" />
<MdBadge Count="@(3)" Size="sm" />
<MdBadge Count="@(99)" Size="lg" />
<MdBadge Variant="primary" Size="lg" Label="Large" />
```

### Color variants & overflow clamping

```nwui
<MdBadge Variant="error" Count="@(1200)" Max="@(999)" />
<MdBadge Variant="primary" Label="New" />
<MdBadge Variant="secondary" Label="Beta" />
<MdBadge Variant="tertiary" Label="M3E" />
```

### Anchored on icons & avatars

```nwui
<div class="relative inline-flex">
    <MdIconButton Variant="tonal" aria-label="Notifications"><Icon Of="@Lucide.Bell" /></MdIconButton>
    <MdBadge Count="@(8)" Size="sm" class="pointer-events-none absolute -top-1 -end-1" />
</div>
```

## API Reference

### MdBadge Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Size` | `string` | `"default"` | Badge scale: sm, default, or lg. |
| `Variant` | `string` | `"error"` | Color role: error, primary, secondary, or tertiary. |
| `Dot` | `bool` | `false` | Renders a compact circular activity dot. |
| `Count` | `int?` | `null` | Numeric badge value (clamped by Max). |
| `Max` | `int` | `999` | Maximum numeric value before showing Max+. |
| `Label` | `string?` | `null` | Custom short text label. |

