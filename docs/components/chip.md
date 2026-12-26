# Chip

## Evidence

- **Scope**: `Chip`, `ChipSet` (installed as `@blueprint/chip`).
- **Status**: Implemented; awaiting batch build, unit, CLI consumer, and browser verification.
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). Kit provides static `Badge` only; no interactive `chip` or `chip-set` component exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Live v4 API reference: [`chip.txt`](https://blazorblueprintui.com/llms/components/chip.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with inline SVG icons and no copied assets or custom JavaScript.
- **Missing evidence**: Batch build, unit tests, CLI install tests, Playwright browser checks, axe-core scans, manual screen reader verification, and physical mobile device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbChip` interactive pill (`data-slot="chip"`, variants, sizes, icon, selection, dismiss, disabled) | None (Kit `Badge` is static only) | `Chip` in `NetWasmBlueprint`: `<span data-slot="chip" data-variant="..." data-size="..." data-state="selected|unselected" data-disabled="...">` with `Prop<string> Variant = "default"` (`default`, `secondary`, `outline`, `destructive`), `Prop<string> Size = "default"` (`sm`, `default`, `lg`), `Signal<bool>? Selected`, `bool DefaultSelected`, `Action<bool>? OnSelectedChange`, `Prop<bool> Selectable = false`, `Prop<bool> Dismissible = false`, `Action? OnDismiss`, `Prop<string> DismissAriaLabel = "Remove"`, `Prop<bool> Disabled = false`, `Slot? Icon`, `Slot? ChildContent`. | TUnit variants, sizes, controlled/uncontrolled selection, dismiss, disabled, no nested buttons |
| `BbChipSet` chip group container (`role="group"`) | None | `ChipSet`: `<div role="group" data-slot="chip-set" class="flex flex-wrap items-center gap-2">` with `ChipSet.Classes`, `Slot? ChildContent`, and `Attributes` forwarded to `<div>`. | TUnit group role, classes, attribute forwarding |

### Deliberate Kit-convention adaptations from Blueprint

- **String props for variants and sizes**: Uses Kit v0.2.0 string props (`"default"`, `"secondary"`, `"outline"`, `"destructive"` and `"sm"`, `"default"`, `"lg"`) with normalization helpers instead of C# enums.
- **Signal-based controlled/uncontrolled selection**: Uses NetWasm.UI `Signal<bool>? Selected` + `bool DefaultSelected` + `Action<bool>? OnSelectedChange` instead of Blazor `EventCallback<bool>`.
- **Guaranteed non-nested native buttons**: Root renders a `<span>`; when `Selectable` is `true`, the label and optional icon render inside a `<button type="button" data-slot="chip-trigger" aria-pressed="...">`, and when `Dismissible` is `true`, the dismiss control renders as a sibling `<button type="button" data-slot="chip-dismiss" aria-label="...">` so buttons are never nested.
- **Zero extra icon dependency**: Inline dismiss `×` `<svg>` avoids any icon package dependency while `Icon` accepts any custom icon or avatar slot.

## Registry and lifecycle

- **Registry entry**: `src/Components/Chip/component.json` (`name: "chip"`, `title: "Chip"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Chip` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Chip.nwui`, `ChipSet.nwui`.
- **State ownership & disposal**: Uncontrolled selection state lives in a component-owned `Signal<bool>` initialized in `OnInit`; controlled selection reads and writes the caller's `Signal<bool>`. All reactive bindings dispose automatically on unmount. Zero custom JS, zero unmanaged handles.
- **Accessibility & presentation**: Non-interactive chips render plain `<span>` elements without button roles; selectable chips expose `aria-pressed="true|false"` on a native `<button type="button">`; dismiss buttons expose `aria-label` (default `"Remove"`) as independent focusable targets; disabled chips set native `disabled` and block callbacks; logical margin `-me-*` aligns the dismiss button cleanly in LTR and RTL.

## Verification

Pending batch verification run:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Pending |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Pending |
| Unit & manifest tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | Pending |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | Pending |
