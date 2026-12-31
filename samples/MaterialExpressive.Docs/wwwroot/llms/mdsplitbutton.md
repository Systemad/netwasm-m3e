# MdSplitButton

> Material Design 3 Expressive split button pairing a primary action with a NwUi.Primitives Menu chevron trigger.

## Install

```bash
dotnet nwui add @m3e/mdsplitbutton
```

- **Registry ID:** `mdsplitbutton`
- **Live Demo:** https://systemad.github.io/material-expressive/mdsplitbutton
- **Files:** `MdSplitButton.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`
- **Registry Dependencies:** `mdmenu`

## Examples

### Filled, tonal & outlined split buttons

```nwui
<MdSplitButton Variant="filled" OnClick="@(() => {})">
    <template slot="Leading"><span>Save</span></template>
    <template slot="MenuItems">
        <MdMenuItem OnSelect="@(_ => {})">Save as draft</MdMenuItem>
    </template>
</MdSplitButton>
```

## API Reference

### MdSplitButton Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"filled"` | Color style: filled, tonal, elevated, or outlined. |
| `Disabled` | `Prop<bool>` | `false` | Disables both primary and menu buttons. |
| `MenuAriaLabel` | `string` | `"More options"` | Accessible label for the chevron menu trigger. |
| `OnClick` | `Action?` | `null` | Primary leading action callback. |
| `Leading` | `Slot?` | `null` | Leading action label and icon. |
| `MenuItems` | `Slot?` | `null` | MdMenuItem entries opened by the chevron button. |

