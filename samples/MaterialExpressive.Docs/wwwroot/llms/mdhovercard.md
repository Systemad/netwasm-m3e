# MdHoverCard

> Material Design 3 Expressive hover preview card powered by NwUi.Primitives Tooltip.

## Install

```bash
dotnet nwui add @m3e/mdhovercard
```

- **Registry ID:** `mdhovercard`
- **Live Demo:** https://systemad.github.io/material-expressive/mdhovercard
- **Files:** `MdHoverCard.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`

## Examples

### Profile & package hover cards (NwUi.Primitives)

```nwui
<MdHoverCard>
    <MdHoverCardTrigger>@("@material-expressive")</MdHoverCardTrigger>
    <MdHoverCardContent>
        <div class="flex items-start gap-3">
            <MdAvatar Fallback="M3" Tone="primary" />
            <div>
                <span class="font-semibold">MaterialExpressive</span>
                <p class="text-xs text-m3-on-surface-variant">Material Design 3 Expressive components.</p>
            </div>
        </div>
    </MdHoverCardContent>
</MdHoverCard>
```

## API Reference

### MdHoverCard Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Open` | `Signal<bool>?` | `null` | Controlled open state signal. |
| `DefaultOpen` | `bool` | `false` | Initial open state when uncontrolled. |
| `OpenDelayMs` | `int?` | `250` | Hover delay before revealing the card. |
| `Trigger.Variant` | `string` | `"link"` | Trigger style: link or none. |
| `Content.Side / Align` | `string` | `"bottom" / "center"` | Anchor placement relative to trigger. |

