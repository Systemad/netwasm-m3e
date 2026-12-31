# MdBox

> Lightweight layout primitive with RTL-safe logical padding (P/Px/Py/Pt/Pb/Ps/Pe) and margin (M/Mx/My/Mt/Mb/Ms/Me) props on the M3 4dp spacing scale.

## Install

```bash
dotnet nwui add @m3e/mdbox
```

- **Registry ID:** `mdbox`
- **Live Demo:** https://systemad.github.io/material-expressive/mdbox
- **Files:** `MdBox.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Padding scale (P)

```nwui
<MdBox P="md" class="rounded-m3-md border border-m3-outline-variant bg-m3-surface-container-low">
    Content with 16dp M3 padding
</MdBox>
```

### Logical per-side padding & margin (RTL-safe)

```nwui
<MdBox Ps="xl" Pe="sm" Py="md" Mt="sm" class="rounded-m3-md bg-m3-surface-container-high">
    RTL-safe inline-start padding
</MdBox>
<MdBox Mx="auto" Mt="md" Px="lg" Py="sm" class="w-fit rounded-m3-full bg-m3-secondary-container">
    Centered with Mx="auto"
</MdBox>
```

## API Reference

### MdBox Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `P` | `string?` | `null` | All-sides padding: none, xs, sm, md, lg, xl. |
| `Px / Py` | `string?` | `null` | Inline (horizontal) / block (vertical) padding. |
| `Pt / Pb / Ps / Pe` | `string?` | `null` | Top, bottom, inline-start, inline-end padding (RTL-safe). |
| `M` | `string?` | `null` | All-sides margin: none, xs, sm, md, lg, xl, auto. |
| `Mx / My` | `string?` | `null` | Inline / block margin (supports auto). |
| `Mt / Mb / Ms / Me` | `string?` | `null` | Top, bottom, inline-start, inline-end margin (RTL-safe, supports auto). |
| `FullWidth / FullHeight` | `bool` | `false` | Applies w-full / h-full. |

