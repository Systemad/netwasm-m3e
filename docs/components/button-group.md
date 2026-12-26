# ButtonGroup

## Evidence

- **Scope**: `ButtonGroup`, `ButtonGroupSeparator`, `ButtonGroupText` (installed as `@blueprint/buttongroup`).
- **Status**: Implemented; awaiting batch build, unit, CLI consumer, and browser verification.
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `buttongroup` entry exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/ButtonGroup) (`BbButtonGroup.razor`, `BbButtonGroupSeparator.razor`, `BbButtonGroupText.razor`).
  - Live v4 API reference: [`button-group.txt`](https://blazorblueprintui.com/llms/components/button-group.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with zero custom JavaScript.
- **Missing evidence**: Batch build, unit tests, CLI install tests, Playwright browser checks, axe-core scans, manual screen reader verification, and physical mobile device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbButtonGroup` (`role="group"`, `Orientation`, `AriaLabel`, `Class`, `ChildContent`, `AdditionalAttributes`) | None | `ButtonGroup` in `NetWasmBlueprint`: renders `<div role="group" data-slot="button-group" data-orientation="...">`. Exposes `Prop<string> Orientation = "horizontal"` (`"horizontal"` or `"vertical"`), `Slot? ChildContent`, `NormalizeOrientation`, `Classes`. Uses logical `rounded-s-none`, `rounded-e-none`, `border-s-0` for horizontal and `rounded-t-none`, `rounded-b-none`, `border-t-0` for vertical. | TUnit orientation normalization, logical border/corner classes, attribute forwarding & reactive toggling |
| `BbButtonGroupSeparator` (`Orientation`, `Class`, `AdditionalAttributes`) | None | `ButtonGroupSeparator`: renders `<div role="separator" data-slot="button-group-separator" data-orientation="..." aria-orientation="...">`. Exposes `Prop<string> Orientation = "vertical"` (`"vertical"` or `"horizontal"`), `NormalizeOrientation`, `Classes`. | TUnit separator orientation, ARIA attributes & class switching |
| `BbButtonGroupText` (`ChildContent`, `Class`, `AdditionalAttributes`) | None | `ButtonGroupText`: renders `<div data-slot="button-group-text">`. Exposes `Classes`, `Slot? ChildContent`, forwards `Attributes`. | TUnit markup, classes & attribute forwarding |

### Deliberate Kit-convention adaptations from Blueprint

- **Logical border and corner utilities**: Uses `rounded-s-none`, `rounded-e-none`, and `border-s-0` instead of physical left/right classes so joined buttons collapse shared borders and outer corners accurately in both LTR and RTL layouts.
- **String orientations instead of C# enums**: Uses `"horizontal"` / `"vertical"` strings matching Kit v0.2.0 (`Separator`, `Tabs`), normalizing unknown inputs safely.
- **Attributes instead of separate `AriaLabel`/`Class` parameters**: Matches Kit v0.2.0 (`@attributes="Attributes"`), allowing callers to supply `aria-label`, `class`, and `data-testid` directly on `<ButtonGroup>`.

## Registry and lifecycle

- **Registry entry**: `src/Components/ButtonGroup/component.json` (`name: "buttongroup"`, `title: "ButtonGroup"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/ButtonGroup` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `ButtonGroup.nwui`, `ButtonGroupSeparator.nwui`, `ButtonGroupText.nwui`.
- **State ownership & disposal**: Stateless flex containers with fine-grained reactive `Prop<string>` orientation bindings tracked and disposed automatically by NetWasm.UI. Zero custom JS, zero unmanaged handles.
- **Accessibility & presentation**: Uses native `role="group"` on `ButtonGroup` and `role="separator"` + `aria-orientation` on `ButtonGroupSeparator`; lifts focused controls (`focus-visible:z-10`) so focus rings remain unobstructed across adjacent borders.

## Verification

Pending batch verification run:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Pending |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Pending |
| Unit & manifest tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | Pending |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | Pending |
