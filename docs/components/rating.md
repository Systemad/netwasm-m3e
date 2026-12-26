# Rating

## Evidence

- **Scope**: `Rating` (installed as `@blueprint/rating`).
- **Status**: Implemented; pending batch solution build, unit tests, CLI consumer install verification, and Playwright browser checks.
- **Kit coverage**: Checked `dotnet nwui list` on `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `rating` entry or equivalent exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Rating) (`BbRating.razor`).
  - Live v4 API reference: [`rating.txt`](https://blazorblueprintui.com/llms/components/rating.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Batch build/tests/browser checks pending coordinator execution; manual screen reader and physical-device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbRating` (`Value`, `ValueChanged`, `Max`, `AllowClear`, `ReadOnly`, `Disabled`, `Size`, `AriaLabel`, `role="radiogroup"`, keyboard navigation, hover preview) | None | `Rating` in `NetWasmBlueprint`: `<div role="radiogroup" data-slot="rating">` containing `Max` (clamped `1..10`) native `<button type="button" role="radio" data-slot="rating-item">` elements with inline star `<svg data-slot="rating-icon">`. Supports `Signal<int>? Value`, `int DefaultValue = 0`, `Action<int>? OnValueChange`, `int Max = 5`, `Prop<string> Size = "default"` (`"sm"` / `"default"` / `"lg"`), `Prop<bool> ReadOnly = false`, `Prop<bool> Disabled = false`, `Prop<bool> AllowClear = true`, `Prop<string> AriaLabel = "Rating"`, keyboard support (`ArrowRight`/`ArrowUp`, `ArrowLeft`/`ArrowDown`, `Home` -> `1`, `End` -> `Max`), roving tabindex, pointer hover preview, and `Attributes` splatted onto `[data-slot=rating]`. | TUnit default, max clamping, size variants, controlled/uncontrolled click & clear, keyboard navigation, read-only/disabled guards, and lifecycle tests |

### Deliberate Kit-convention adaptations from Blueprint

- **Integer star selection with inline SVG**: Uses `Signal<int>? Value` / `int DefaultValue` with clamped `Max` (`1..10`) and self-contained inline star `<svg>` paths via `Html.SvgEl`, requiring zero icon package dependencies or custom JS.
- **Native `<button type="button" role="radio">` items with roving tabindex**: Renders each star as an accessible radio button inside `role="radiogroup"` with `aria-checked`, `aria-label`, roving `tabindex`, and `ListenerFlags.PreventDefaultKeys` for `ArrowRight`, `ArrowLeft`, `ArrowUp`, `ArrowDown`, `Home`, and `End`.
- **String size variants**: Uses `"sm"` (`size-4`), `"default"` (`size-6`), and `"lg"` (`size-8`) aligned with NetWasm.UI.Kit string variant conventions.

## Registry and lifecycle

- **Registry entry**: `src/Components/Rating/component.json` (`name: "rating"`, `title: "Rating"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Rating` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Rating.cs`.
- **State ownership & disposal**: Supports controlled (`Value`) and uncontrolled (`DefaultValue`) modes plus local hover preview signal; NetWasm.UI disposes all reactive effects and event listeners automatically with the component scope. No JS interop, timers, or unmanaged handles.
- **Accessibility, RTL & motion**: Native `role="radiogroup"` / `role="radio"` with `aria-checked`, `aria-label`, `aria-readonly`, `aria-disabled`, roving `tabindex`, keyboard navigation with focus sync, `motion-reduce:transition-none` / `motion-reduce:hover:scale-100`, logical Tailwind v4 utilities only, and semantic Kit tokens.

## Verification

Pending batch verification by coordinator (solution build, `dotnet nwui registry build`, TUnit + CLI consumer tests, and Playwright browser checks across Chromium, Firefox, and WebKit).

### Skipped / pending checks

- **Solution build, unit tests, CLI consumer install, and Playwright browser tests**: Deferred to batch verification run.
- **Manual screen reader & physical mobile device checks**: Pending.
