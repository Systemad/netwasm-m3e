# MdAccordion

> Material Design 3 Expressive separated-card accordion powered by NwUi.Primitives Accordion.

## Install

```bash
dotnet nwui add @m3e/mdaccordion
```

- **Registry ID:** `mdaccordion`
- **Live Demo:** https://systemad.github.io/material-expressive/mdaccordion
- **Files:** `MdAccordion.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`

## Examples

### Separated expressive cards (NwUi.Primitives)

```nwui
<MdAccordion DefaultValue="tokens">
    <MdAccordionItem Value="tokens">
        <MdAccordionTrigger>How are M3 tokens structured?</MdAccordionTrigger>
        <MdAccordionContent>26 OKLCH roles under --m3-*.</MdAccordionContent>
    </MdAccordionItem>
</MdAccordion>
```

### Multiple items open simultaneously

```nwui
<MdAccordion Multiple="@(true)">
    <MdAccordionItem Value="m1">...</MdAccordionItem>
    <MdAccordionItem Value="m2">...</MdAccordionItem>
</MdAccordion>
```

## API Reference

### MdAccordion Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<string?>?` | `null` | Controlled open item value. |
| `DefaultValue` | `string?` | `null` | Initially expanded item value. |
| `Collapsible` | `bool` | `true` | Allows closing the currently open item. |
| `Multiple` | `bool` | `false` | Allows multiple items open simultaneously. |
| `Disabled` | `Prop<bool>` | `false` | Disables all items. |

