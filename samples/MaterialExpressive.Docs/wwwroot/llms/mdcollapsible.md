# MdCollapsible

> Material Design 3 Expressive single-section collapsible disclosure powered by NwUi.Primitives Disclosure.

## Install

```bash
dotnet nwui add @m3e/mdcollapsible
```

- **Registry ID:** `mdcollapsible`
- **Live Demo:** https://systemad.github.io/material-expressive/mdcollapsible
- **Files:** `MdCollapsible.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`

## Examples

### Smooth height expand & collapse

```nwui
<MdCollapsible DefaultOpen="@(true)" Title="Show advanced build flags">
    <p>Smoothly animated disclosure body.</p>
</MdCollapsible>
```

### Clamped preview text with ellipsis (PreviewLines)

```nwui
<MdCollapsible Title="Release notes" PreviewLines="@(2)">
    <p>Shows 2 lines with an ellipsis when collapsed, and expands to full text when opened.</p>
</MdCollapsible>
```

## API Reference

### MdCollapsible Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Title` | `string?` | `null` | Plain text trigger heading (alternative to Trigger slot). |
| `Trigger` | `Slot?` | `null` | Custom trigger header slot (<template slot="Trigger">). |
| `PreviewLines` | `int?` | `null` | Optional clamped preview lines (1–4) with ellipsis when collapsed. Null collapses to 0 height. |
| `Open` | `Signal<bool>?` | `null` | Controlled open state signal. |
| `DefaultOpen` | `bool` | `false` | Initial open state when uncontrolled. |
| `OnOpenChange` | `Action<bool>?` | `null` | Callback invoked when toggled. |
| `Disabled` | `Prop<bool>` | `false` | Disables toggling. |

