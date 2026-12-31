# MdBottomSheet

> Material Design 3 Expressive modal bottom sheet powered by NwUi.Primitives native dialog with drag handle pill and spring slide motion.

## Install

```bash
dotnet nwui add @m3e/mdbottomsheet
```

- **Registry ID:** `mdbottomsheet`
- **Live Demo:** https://systemad.github.io/material-expressive/mdbottomsheet
- **Files:** `MdBottomSheet.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdbutton`

## Examples

### Modal bottom sheet with drag handle (NwUi.Primitives)

```nwui
<MdBottomSheet Open="@open">
    <MdBottomSheetTrigger Variant="tonal">Open bottom sheet</MdBottomSheetTrigger>
    <MdBottomSheetContent>
        <MdBottomSheetHeader>
            <MdBottomSheetTitle>Share workspace</MdBottomSheetTitle>
            <MdBottomSheetDescription>Choose access options.</MdBottomSheetDescription>
        </MdBottomSheetHeader>
        <MdBottomSheetFooter>
            <MdBottomSheetClose Variant="text">Done</MdBottomSheetClose>
        </MdBottomSheetFooter>
    </MdBottomSheetContent>
</MdBottomSheet>
```

## API Reference

### MdBottomSheet Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Open` | `Signal<bool>?` | `null` | Controlled open state signal. |
| `DefaultOpen` | `bool` | `false` | Initial open state when uncontrolled. |
| `OnOpenChange` | `Action<bool>?` | `null` | Callback invoked when open state changes. |

### MdBottomSheetContent Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `ShowHandle` | `bool` | `true` | Displays the centered 32x4dp M3 drag handle pill. |
| `CloseOnBackdrop` | `Prop<bool>` | `true` | Closes the sheet when clicking the scrim. |

