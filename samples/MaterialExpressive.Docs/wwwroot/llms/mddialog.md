# MdDialog

> Material Design 3 Expressive modal dialog powered by NwUi.Primitives native dialog with rounded-m3-xl surface and spring motion.

## Install

```bash
dotnet nwui add @m3e/mddialog
```

- **Registry ID:** `mddialog`
- **Live Demo:** https://systemad.github.io/material-expressive/mddialog
- **Files:** `MdDialog.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdbutton`

## Examples

### Modal M3 dialog (NwUi.Primitives)

```nwui
<MdDialog Open="@open">
    <MdDialogTrigger Variant="filled">Open dialog</MdDialogTrigger>
    <MdDialogContent>
        <MdDialogHeader>
            <MdDialogTitle>Reset theme tokens?</MdDialogTitle>
            <MdDialogDescription>Restores defaults.</MdDialogDescription>
        </MdDialogHeader>
        <MdDialogFooter>
            <MdDialogClose Variant="text">Cancel</MdDialogClose>
            <MdDialogClose Variant="filled">Reset</MdDialogClose>
        </MdDialogFooter>
    </MdDialogContent>
</MdDialog>
```

## API Reference

### MdDialog Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Open` | `Signal<bool>?` | `null` | Controlled open state signal. |
| `DefaultOpen` | `bool` | `false` | Initial open state when uncontrolled. |
| `OnOpenChange` | `Action<bool>?` | `null` | Callback invoked when open state changes. |

### MdDialogContent Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `CloseOnBackdrop` | `Prop<bool>` | `true` | Closes the dialog when clicking the scrim. |
| `ChildContent` | `Slot?` | `null` | MdDialogHeader, body, and MdDialogFooter. |

### MdDialogTrigger / MdDialogClose Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"tonal" / "text"` | MdButton variant, or "none" for unstyled. |
| `Size` | `string` | `"sm"` | MdButton size (xs, sm, md, lg, xl). |

