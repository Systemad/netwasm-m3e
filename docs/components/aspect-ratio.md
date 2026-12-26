# AspectRatio

## Evidence

- **Scope**: `AspectRatio` (installed as `@blueprint/aspectratio`).
- **Status**: Implemented; awaiting batch build, unit, CLI consumer, and browser verification.
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `aspectratio` entry exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/AspectRatio) (`BbAspectRatio.razor`).
  - Live v4 API reference: [`aspect-ratio.txt`](https://blazorblueprintui.com/llms/components/aspect-ratio.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with zero custom JavaScript.
- **Missing evidence**: Batch build, unit tests, CLI install tests, Playwright browser checks, axe-core scans, manual screen reader verification, and physical mobile device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbAspectRatio` container (`Ratio`, `ChildContent`, `Class`, `AdditionalAttributes`) | None | `AspectRatio` in `NetWasmBlueprint`: renders `<div data-slot="aspect-ratio" data-ratio="..." class="..." style="...">`. Exposes `Prop<string> Preset = "video"` (`square`, `video`, `4/3`, `3/2`, `16/10`, `21/9`, `portrait`), `Prop<double?> Ratio` (optional numeric override emitting `style="aspect-ratio: ..."` without `CultureInfo`), `Slot? ChildContent`, plus `NormalizePreset`, `Classes`, `FormatRatio`, `GetStyle`, `GetDataRatio`. | TUnit preset utility mapping, numeric ratio formatting & override, invalid input fallback, attribute forwarding & lifecycle |

### Deliberate Kit-convention adaptations from Blueprint

- **Tailwind preset utilities plus numeric override**: Supports common aspect-ratio presets via literal Tailwind v4 utilities (`aspect-square`, `aspect-video`, `aspect-[4/3]`, `aspect-[3/2]`, `aspect-[16/10]`, `aspect-[21/9]`, `aspect-[3/4]`) with no inline `style` when `Ratio` is unset, while also honoring Blueprint's numeric `Ratio` (`double?`) override via CSS `aspect-ratio`.
- **Globalization-free numeric formatting**: Formats numeric ratios using ASCII integer arithmetic up to four decimal places with trailing zeros removed, avoiding `CultureInfo` and `string.Format` in NetWasm AOT bundles.
- **Attributes instead of separate `Class` parameter**: Matches Kit v0.2.0 (`@attributes="Attributes"`), allowing callers to add `rounded-md`, `overflow-hidden`, `aria-label`, or `data-testid` directly on the container.

## Registry and lifecycle

- **Registry entry**: `src/Components/AspectRatio/component.json` (`name: "aspectratio"`, `title: "AspectRatio"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/AspectRatio` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `AspectRatio.nwui`.
- **State ownership & disposal**: Stateless wrapper with fine-grained reactive `Prop<T>` bindings tracked and disposed automatically by NetWasm.UI. Zero custom JS, zero unmanaged handles.
- **Accessibility & presentation**: Pure layout container (`relative w-full`) preserving intrinsic media geometry across responsive widths, light/dark themes, and RTL layouts.

## Verification

Pending batch verification run:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Pending |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Pending |
| Unit & manifest tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | Pending |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | Pending |
