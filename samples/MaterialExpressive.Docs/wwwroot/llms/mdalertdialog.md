# MdAlertDialog

> Material Design 3 Expressive confirmation and destructive alert dialog powered by NwUi.Primitives AlertDialog.

## Install

```bash
dotnet nwui add @m3e/mdalertdialog
```

- **Registry ID:** `mdalertdialog`
- **Live Demo:** https://systemad.github.io/material-expressive/mdalertdialog
- **Files:** `MdAlertDialog.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdbutton`

## Examples

### Destructive & confirmation alert dialogs

```nwui
<MdAlertDialog>
    <MdAlertDialogTrigger Variant="filled">Delete project</MdAlertDialogTrigger>
    <MdAlertDialogContent>
        <MdAlertDialogHeader>
            <MdAlertDialogTitle>Delete workspace?</MdAlertDialogTitle>
            <MdAlertDialogDescription>This action cannot be undone.</MdAlertDialogDescription>
        </MdAlertDialogHeader>
        <MdAlertDialogFooter>
            <MdAlertDialogCancel>Cancel</MdAlertDialogCancel>
            <MdAlertDialogAction Destructive="@(true)">Delete</MdAlertDialogAction>
        </MdAlertDialogFooter>
    </MdAlertDialogContent>
</MdAlertDialog>
```

## API Reference

### MdAlertDialogAction Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Destructive` | `bool` | `false` | Applies M3 error container styling (bg-m3-error text-m3-on-error). |
| `Variant` | `string` | `"filled"` | M3 button variant when Destructive is false. |
| `Size` | `string` | `"sm"` | M3 button size preset. |

