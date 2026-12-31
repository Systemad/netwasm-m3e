# MdTypography

> Material Design 3 Expressive 30-style baseline and emphasized typography scale.

## Install

```bash
dotnet nwui add @m3e/mdtypography
```

- **Registry ID:** `mdtypography`
- **Live Demo:** https://systemad.github.io/material-expressive/mdtypography
- **Files:** `MdTypography.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Display & Headline roles

```nwui
<MdTypography Role="display" Size="lg">Display Large</MdTypography>
<MdTypography Role="headline" Size="md" Emphasized="@(true)">Headline Medium</MdTypography>
```

### Title, Body & Label scales (Baseline vs Emphasized)

```nwui
<MdTypography Role="title" Size="md" Emphasized="@(true)">Title Medium</MdTypography>
<MdTypography Role="body" Size="lg">Body Large</MdTypography>
<MdTypography Role="label" Size="lg" Emphasized="@(true)">Label Large</MdTypography>
```

## API Reference

### MdTypography Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Role` | `string` | `"body"` | Type role: display, headline, title, body, or label. |
| `Size` | `string` | `"md"` | Scale step: sm, md, or lg. |
| `Emphasized` | `bool` | `false` | Switches from baseline to M3 Expressive emphasized weight/tracking. |

