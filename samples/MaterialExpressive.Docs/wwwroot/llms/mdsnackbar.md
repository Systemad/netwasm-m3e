# MdSnackbar

> Material Design 3 inverse-surface snackbar with optional action button and dismiss control.

## Install

```bash
dotnet nwui add @m3e/mdsnackbar
```

- **Registry ID:** `mdsnackbar`
- **Live Demo:** https://systemad.github.io/material-expressive/mdsnackbar
- **Files:** `MdSnackbar.nwui`, `MdSnackbarQueue.cs`, `MdSnackbarStack.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Inverse-surface snackbar with action & dismiss

```nwui
<MdSnackbar Open="@showLive"
            Message="Theme preset saved"
            ActionLabel="Undo"
            ShowClose="@(true)"
            OnAction="@(() => showLive.Value = false)" />
```

### Multiple stacked snackbars (List & Overlapping Deck)

```nwui
private readonly MdSnackbarQueue queue = new() { MaxVisible = 4 };

// Push multiple stacked snackbars with auto-dismiss:
queue.Push("File uploaded", actionLabel: "Undo", autoDismissMs: 4500);

// Vertical list:
<MdSnackbarStack Queue="@queue" Layout="stack" Position="bottom-end" />

// Overlapping deck (fans out on hover/focus):
<MdSnackbarStack Queue="@queue" Layout="overlap" Position="bottom-end" />
```

## API Reference

### MdSnackbar Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Open` | `Signal<bool>?` | `null` | Controlled visibility signal; renders inline when null. |
| `Message` | `string` | `""` | Primary status message text. |
| `ActionLabel` | `string` | `""` | Optional inline action button label. |
| `ShowClose` | `bool` | `false` | Displays a dismiss icon button. |
| `CloseLabel` | `string` | `"Dismiss"` | Accessible aria-label for the close button. |
| `OnAction` | `Action?` | `null` | Callback when the action button is clicked. |
| `OnDismiss` | `Action?` | `null` | Callback when dismissed. |
| `ChildContent` | `Slot?` | `null` | Custom rich message content overriding Message. |

### MdSnackbarStack Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Queue` | `MdSnackbarQueue?` | `null` | Reactive queue managing stacked snackbars and auto-dismiss. |
| `Layout` | `string` | `"stack"` | Stacking mode: stack (vertical list) or overlap (card deck that fans out on hover/focus). |
| `Position` | `string` | `"bottom-end"` | Viewport anchor when Inline is false: bottom-end, bottom-center, bottom-start, top-end, top-center. |
| `Inline` | `bool` | `false` | Renders the stack inline instead of fixed to the viewport. |

