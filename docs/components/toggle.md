# Toggle

## Evidence

- **Scope**: `Toggle`, `ToggleGroup`, `ToggleGroupItem` (installed as `@blueprint/toggle`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`) bundled catalog and `NwUi.Primitives`. Kit provides `Button` and `Switch`, but neither a two-state toggle button nor a single/multiple selection toggle group. Decision: new standalone native NetWasmBlueprint registry family.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Toggle) (`BbToggle.razor`, `BbToggleGroup.razor`, `BbToggleGroupItem.razor`).
  - Live v4 API references: [`toggle.txt`](https://blazorblueprintui.com/llms/components/toggle.txt), [`toggle-group.txt`](https://blazorblueprintui.com/llms/components/toggle-group.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI with zero custom JavaScript.
- **Missing evidence**: Batch build, TUnit, CLI registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbToggle` pressed/unpressed `<button>` with `aria-pressed`, `data-state="on\|off"`, `default`/`outline` variants, `sm`/`default`/`lg` sizes, and disabled state | None | `Toggle` in `NetWasmBlueprint`: `<button type="button" data-slot="toggle" data-variant="..." data-size="..." data-state="on\|off" aria-pressed="true\|false">`. Props: `Signal<bool>? Pressed`, `bool DefaultPressed`, `Action<bool>? OnPressedChange`, `Prop<string> Variant = "default"` (`"default" \| "outline"`), `Prop<string> Size = "default"` (`"sm" \| "default" \| "lg"`), `Prop<bool> Disabled = false`, `Slot? ChildContent`, `Attributes`. Supports both controlled (`Pressed`) and uncontrolled (`DefaultPressed`) modes. Static `Classes(variant, size)` and normalizers exposed. | TUnit defaults, controlled/uncontrolled state, variants, sizes, disabled blocking, attribute forwarding |
| `BbToggleGroup` container managing single or multiple selection, shared variant/size/orientation/disabled state, and cascading context | None | `ToggleGroup` in `NetWasmBlueprint`: `<div role="group" data-slot="toggle-group" data-type="single\|multiple" data-variant="..." data-size="..." data-orientation="...">`. Props: `Prop<string> Type = "single"` (`"single" \| "multiple"`), `Prop<string> Variant = "default"`, `Prop<string> Size = "default"`, `Prop<string> Orientation = "horizontal"` (`"horizontal" \| "vertical"`), `Prop<bool> Disabled = false`, `Signal<string?>? Value`, `string? DefaultValue`, `Action<string?>? OnValueChange`, `Signal<IReadOnlyList<string>>? Values`, `IReadOnlyList<string>? DefaultValues`, `Action<IReadOnlyList<string>>? OnValuesChange`, `Slot? ChildContent`, `Attributes`. Provides scoped reactive `ToggleGroupContext` to descendant items. | TUnit single & multiple selection (controlled & uncontrolled), orientation, disabled propagation, reactive context |
| `BbToggleGroupItem` toggle button inheriting group styling and toggling selection | None | `ToggleGroupItem` in `NetWasmBlueprint`: `<button type="button" data-slot="toggle-group-item" data-state="on\|off" aria-pressed="true\|false">`. Props: `Prop<string> Value`, `Prop<bool> Disabled = false`, `Slot? ChildContent`, `Attributes`. Inherits `Variant`, `Size`, `Orientation`, and `Disabled` from `ToggleGroupContext`; applies logical segmented-control borders and radii (`first:rounded-s-md`, `last:rounded-e-md`, `border-s-0`, `first:border-s`) for outline groups. | TUnit segmented styling, individual & group disabled blocking, standalone safety, 20 lifecycle cycles |

## Registry and lifecycle

- **Registry entry**: `src/Components/Toggle/component.json` (`name: "toggle"`, `title: "Toggle"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Toggle` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Toggle.cs`, `ToggleGroup.nwui`, `ToggleGroupItem.cs`.
- **State ownership & disposal**: `Toggle` owns an internal `Signal<bool>` when uncontrolled and binds directly to the caller's `Signal<bool>` when controlled. `ToggleGroup` owns uncontrolled single/multiple signals and provides a scoped `ToggleGroupContext` whose reactive getters are read inside `ToggleGroupItem` bindings, disposing automatically with the component tree. Zero JavaScript interop or manual subscriptions.
- **Accessibility & presentation**: Native `<button type="button">` elements with `aria-pressed="true" | "false"`, `data-state="on" | "off"`, native `disabled` attribute, `<div role="group">` container with `aria-disabled="true"` when disabled, `focus-visible` ring styling with elevated `z-10` inside segmented groups, and 100% logical Tailwind v4 utilities (`first:rounded-s-md`, `last:rounded-e-md`, `border-s-0`, `first:border-s`) that mirror automatically in RTL.

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification.
