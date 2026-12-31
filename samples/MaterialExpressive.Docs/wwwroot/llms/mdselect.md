# MdSelect

> Material Design 3 Expressive outlined and filled select powered by NwUi.Primitives Select.

## Install

```bash
dotnet nwui add @m3e/mdselect
```

- **Registry ID:** `mdselect`
- **Live Demo:** https://systemad.github.io/material-expressive/mdselect
- **Files:** `MdSelect.cs`
- **NuGet Dependencies:** `NwUi`, `NwUi.Primitives`

## Examples

### Outlined & filled M3 select (NwUi.Primitives)

```nwui
<MdSelect Value="@scheme">
    <MdSelectTrigger Variant="outlined" aria-label="Scheme">
        <MdSelectValue Placeholder="Choose scheme" />
    </MdSelectTrigger>
    <MdSelectContent>
        <MdSelectItem Value="expressive">Expressive</MdSelectItem>
        <MdSelectItem Value="vibrant">Vibrant</MdSelectItem>
    </MdSelectContent>
</MdSelect>
```

### Clear a required scheme to see validation

```nwui
<div class="flex w-full max-w-md flex-col gap-4">
    <MdSelect Value="@palette" Clearable="@(true)" FullWidth="@(true)" Required="@(true)"
              Error="@(string.IsNullOrEmpty(palette.Value))"
              SupportingText="@(string.IsNullOrEmpty(palette.Value) ? "Choose a color scheme" : "Used for new projects")">
        <template slot="Leading"><Icon Of="@Lucide.Palette" /></template>
        <MdSelectTrigger aria-label="Default color scheme">
            <MdSelectValue Placeholder="Choose scheme" />
        </MdSelectTrigger>
        <MdSelectContent>
            <MdSelectItem Value="expressive">Expressive</MdSelectItem>
            <MdSelectItem Value="vibrant">Vibrant</MdSelectItem>
        </MdSelectContent>
    </MdSelect>
    <MdSelect Disabled="@(true)" DefaultValue="standard" SupportingText="Managed by your organization">
        <MdSelectTrigger Variant="filled" aria-label="Locked contrast">
            <MdSelectValue Placeholder="Contrast" />
        </MdSelectTrigger>
        <MdSelectContent>
            <MdSelectItem Value="standard">Standard</MdSelectItem>
        </MdSelectContent>
    </MdSelect>
</div>
```

## API Reference

### MdSelect Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Value` | `Signal<string?>?` | `null` | Controlled selected value signal. |
| `DefaultValue` | `string?` | `null` | Initial value when uncontrolled. |
| `OnValueChange` | `Action<string>?` | `null` | Receives the selected value or an empty string on clear. |
| `Trigger.Variant` | `string` | `"outlined"` | Field style: outlined or filled. |
| `Clearable` | `bool` | `false` | Shows a clear button beside an enabled trigger with a selection. |
| `FullWidth` | `bool` | `false` | Expands the select and trigger to the available width. |
| `Leading` | `Slot?` | `null` | Decorative icon inside the trigger before the value. |
| `Error` | `bool` | `false` | Applies error colors and marks the trigger invalid. |
| `SupportingText` | `string?` | `null` | Helper or validation message below the trigger. |
| `Required` | `bool` | `false` | Requires a selection for form submission. |
| `Open` | `Signal<bool>?` | `null` | Controlled open state. |
| `DefaultOpen` | `bool` | `false` | Initial open state when uncontrolled. |
| `OnOpenChange` | `Action<bool>?` | `null` | Receives changes to the open state. |
| `Disabled` | `bool` | `false` | Disables the select control. |
| `Name` | `string?` | `null` | Form field name for hidden input submission. |

