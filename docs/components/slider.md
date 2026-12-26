# Slider

## Evidence

- **Scope**: `Slider` (installed as `@blueprint/slider`).
- **Status**: Implemented; pending batch solution build, unit tests, CLI consumer install verification, and Playwright browser checks.
- **Kit coverage**: Checked `dotnet nwui list` on `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `slider` entry or equivalent exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Slider) (`BbSlider.razor`) and [`Primitives/Slider`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Primitives/Primitives/Slider).
  - Live v4 API reference: [`slider.txt`](https://blazorblueprintui.com/llms/components/slider.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Batch build/tests/browser checks pending coordinator execution; manual screen reader and physical-device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbSlider` (`Value`, `DefaultValue`, `ValueChanged`, `Min`, `Max`, `Step`, `Disabled`, keyboard & pointer interaction, track + filled range + thumb, ARIA `valuemin`/`valuemax`/`valuenow`) | None | `Slider` in `NetWasmBlueprint`: `<div data-slot="slider">` wrapping a styled visual track (`data-slot="slider-track"`), inline-start filled range bar (`data-slot="slider-range"`), overlaid accessible `<input type="range" data-slot="slider-input">`, and optional `<span data-slot="slider-value">` when `ShowValue` is `true`. Supports `Signal<double>? Value`, `double DefaultValue = 0`, `Action<double>? OnValueChange`, `Prop<double> Min = 0`, `Prop<double> Max = 100`, `Prop<double> Step = 1`, `Prop<bool> Disabled = false`, `Prop<bool> ShowValue = false`, `Prop<string> Size = "default"` (`"sm"` / `"default"` / `"lg"`), `Prop<string?> AriaLabel`, `Prop<string?> Name`, and `Attributes` splatted onto `[data-slot=slider]`. | TUnit default, size variants, clamping, ASCII invariant parsing/formatting, controlled/uncontrolled input & change, `ShowValue`, disabled, and lifecycle tests |

### Deliberate Kit-convention adaptations from Blueprint

- **Native `<input type="range">` with zero JavaScript**: Overlays a styled native `<input type="range">` across the visual track instead of custom JS pointer-capture drag handlers, providing native mouse, touch, and keyboard (`Arrow*`, `PageUp`, `PageDown`, `Home`, `End`) support across all browsers with zero JS interop.
- **Logical inline-start range fill**: Uses inline `width: <pct>%` on `[data-slot=slider-range]` so both the filled bar and the native range thumb progress from inline-start to inline-end automatically in LTR and RTL.
- **Invariant ASCII double parsing and formatting**: Parses `DomEvent.Value` and formats numeric attributes/readout via pure ASCII helpers (`TryParseInvariantDouble`, `FormatNumber`) without `CultureInfo` or `string.Format`, keeping Wasm size minimal.
- **Optional value readout and size variants**: Adds `ShowValue` (`tabular-nums`) and `Size` (`"sm"`, `"default"`, `"lg"`) aligned with Kit conventions.

## Registry and lifecycle

- **Registry entry**: `src/Components/Slider/component.json` (`name: "slider"`, `title: "Slider"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Slider` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Slider.cs`.
- **State ownership & disposal**: Supports controlled (`Value`) and uncontrolled (`DefaultValue`) state; NetWasm.UI disposes all reactive bindings and listeners automatically with the component scope. No JS interop, timers, or unmanaged handles.
- **Accessibility, RTL & motion**: Native `<input type="range">` semantics with `aria-valuemin`, `aria-valuemax`, `aria-valuenow`, optional `AriaLabel`, visible focus ring on thumb, `motion-reduce:transition-none`, logical LTR/RTL fill and thumb direction, and semantic Kit tokens (`bg-muted`, `bg-primary`, `border-primary`, `bg-background`, `ring-ring/50`).

## Verification

Pending batch verification by coordinator (solution build, `dotnet nwui registry build`, TUnit + CLI consumer tests, and Playwright browser checks across Chromium, Firefox, and WebKit).

### Skipped / pending checks

- **Solution build, unit tests, CLI consumer install, and Playwright browser tests**: Deferred to batch verification run.
- **Manual screen reader & physical mobile device checks**: Pending.
