# MdTextField

> Material Design 3 filled and outlined text field with label, supporting/error text, and reactive value binding.

## Install

```bash
dotnet nwui add @m3e/mdtextfield
```

- **Registry ID:** `mdtextfield`
- **Live Demo:** https://systemad.github.io/material-expressive/mdtextfield
- **Files:** `MdTextField.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Outlined, filled & error

```nwui
<MdTextField Variant="outlined" Label="Project name" Value="@name" SupportingText="Shown in header" />
<MdTextField Variant="filled" Label="Seed hex" DefaultValue="#6750A4" />
```

### Unit price and character counts

```nwui
<div class="flex w-full max-w-xl flex-col gap-4">
    <MdTextField Label="Unit price" DefaultValue="12.50" Required="@(true)" Clearable="@(true)"
                 MaxLength="@(8)" ShowCounter="@(true)" SupportingText="Enter up to 8 characters" inputmode="decimal">
        <template slot="Prefix">$</template>
        <template slot="Suffix">/ kg</template>
    </MdTextField>
    <MdTextField Label="Product notes" ShowCounter="@(true)" Placeholder="Add a note" />
    <MdTextField Label="Product ID" DefaultValue="PRD-104" ReadOnly="@(true)" FullWidth="@(false)" />
</div>
```

### Native time input

```nwui
<MdTextField Type="time"
             Label="Start time"
             DefaultValue="09:00"
             min="08:00"
             max="18:00"
             step="900" />
```

## API Reference

### MdTextField Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"outlined"` | Field style: outlined or filled. |
| `Type` | `string` | `"text"` | Native input type attribute. |
| `Label` | `string?` | `null` | Visible field label. |
| `Placeholder` | `string?` | `null` | Placeholder hint text. |
| `SupportingText` | `string?` | `null` | Helper or validation message below the field. |
| `Error` | `bool` | `false` | Applies M3 error styling and aria-invalid. |
| `Disabled` | `bool` | `false` | Disables input editing. |
| `Prefix` | `Slot?` | `null` | Text or icon before the input. |
| `Suffix` | `Slot?` | `null` | Text or icon after the input. |
| `Clearable` | `bool` | `false` | Shows a clear button for nonempty editable fields. |
| `ReadOnly` | `bool` | `false` | Allows focus and copying while preventing edits. |
| `Required` | `bool` | `false` | Requires a value and marks the label with an asterisk. |
| `MaxLength` | `int?` | `null` | Native character limit for text inputs. |
| `ShowCounter` | `bool` | `false` | Shows the character count and optional limit below the input. |
| `FullWidth` | `bool` | `true` | Fills the available width. Set false for w-72. |
| `Value` | `Signal<string>?` | `null` | Controlled text value signal. |
| `DefaultValue` | `string` | `""` | Initial value when uncontrolled. |
| `OnValueChange` | `Action<string>?` | `null` | Receives the edited value or an empty string on clear. |

