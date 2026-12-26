# ScrollArea

## Evidence

- **Scope**: `ScrollArea` (installed as `@blueprint/scrollarea`).
- **Status**: Implemented; awaiting batch build, unit, CLI consumer, and browser verification.
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `scrollarea` entry exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/ScrollArea) (`BbScrollArea.razor`, `BbScrollBar.razor`).
  - Live v4 API reference: [`scroll-area.txt`](https://blazorblueprintui.com/llms/components/scroll-area.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with zero custom JavaScript.
- **Missing evidence**: Batch build, unit tests, CLI install tests, Playwright browser checks, axe-core scans, manual screen reader verification, and physical mobile device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbScrollArea` outer container & viewport (`Orientation`, `Height`, `ViewportClass`, `ChildContent`, `AdditionalAttributes`) | None | `ScrollArea` in `NetWasmBlueprint`: renders `<div data-slot="scroll-area" data-orientation="..." data-scrollbar="...">` wrapping keyboard-focusable `<div data-slot="scroll-area-viewport" tabindex="0">`. Exposes `Prop<string> Orientation = "vertical"`, `Prop<string> Scrollbar = "auto"`, `Prop<string?> Height`, `Prop<string?> ViewportClass`, `Slot? ChildContent`, plus `Classes`, `NormalizeOrientation`, `NormalizeScrollbar`, `GetStyle`, `ViewportClasses`. | TUnit orientation/scrollbar normalization, height style, viewport class & attribute forwarding |
| `BbScrollBar` JS-driven overlay scrollbar (`Auto`, `Always`, `Hover`, `Hidden`) | None | Replaced with CSS-first native scrolling (`Scrollbar = "auto"` uses `[scrollbar-width:thin] [scrollbar-color:var(--border)_transparent]`; `"hidden"` uses `[scrollbar-width:none] [&::-webkit-scrollbar]:hidden`) so scrolling stays smooth, accessible, and zero-JS on desktop and touch devices. | TUnit scrollbar classes & reactive switching |

### Deliberate Kit-convention adaptations from Blueprint

- **CSS-first zero-JS scrollbar styling**: Blazor Blueprint hides native scrollbars and positions a custom overlay thumb via JS interop (`BbScrollBar`). NetWasmBlueprint adopts a zero-JS CSS-first viewport using standard CSS `scrollbar-width` / `scrollbar-color` utilities and native browser touch/wheel/keyboard scrolling without JS interop or overlay thumb drift.
- **String variants instead of C# enums**: `Orientation` (`"vertical"`, `"horizontal"`, `"both"`) and `Scrollbar` (`"auto"`, `"hidden"`) follow NetWasm.UI.Kit string-variant conventions and normalize unknown values safely to defaults.
- **Attributes instead of separate `Class` parameter**: Matches Kit v0.2.0 (`@attributes="Attributes"`), letting callers attach `class`, `aria-label`, `role`, and `data-testid` directly to the outer `scroll-area` root while using `ViewportClass` for the inner viewport.

## Registry and lifecycle

- **Registry entry**: `src/Components/ScrollArea/component.json` (`name: "scrollarea"`, `title: "ScrollArea"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/ScrollArea` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `ScrollArea.nwui`.
- **State ownership & disposal**: Stateless wrapper with fine-grained reactive `Prop<T>` bindings tracked and disposed automatically by NetWasm.UI. Zero custom JS, zero unmanaged handles.
- **Accessibility & presentation**: Inner viewport sets `tabindex="0"` and a visible `focus-visible` ring so keyboard users can focus and scroll overflowing regions with arrow and page keys. Uses logical flex layout and `--border` / `--ring` theme tokens for light, dark, and RTL modes.

## Verification

Pending batch verification run:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Pending |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Pending |
| Unit & manifest tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | Pending |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | Pending |
