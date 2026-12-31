# MdSkeleton

> Material Design 3 skeleton placeholder using surface-container-highest and M3 corner tokens.

## Install

```bash
dotnet nwui add @m3e/mdskeleton
```

- **Registry ID:** `mdskeleton`
- **Live Demo:** https://systemad.github.io/material-expressive/mdskeleton
- **Files:** `MdSkeleton.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Profile & card placeholders

```nwui
<MdSkeleton Shape="full" class="size-12" />
<MdSkeleton Shape="lg" class="h-24 w-full" />
```

### Shape tokens (xs, sm, md, lg, xl, full)

```nwui
<MdSkeleton Shape="xs" class="size-12" />
<MdSkeleton Shape="md" class="size-12" />
<MdSkeleton Shape="xl" class="size-12" />
<MdSkeleton Shape="full" class="size-12" />
```

## API Reference

### MdSkeleton Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Shape` | `string` | `"md"` | Corner radius token: none, xs, sm, md, lg, xl, or full. |

