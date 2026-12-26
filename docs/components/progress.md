# Progress

## Evidence

- **Scope**: `Progress` (installed as `@blueprint/progress`).
- **Status**: Implemented; pending batch solution build, unit tests, CLI consumer install verification, and Playwright browser checks.
- **Kit coverage**: Checked `dotnet nwui list` on `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `progress` entry or equivalent exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Progress) (`BbProgress.razor`) and [`Primitives/Progress`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Primitives/Primitives/Progress) (`BbProgress.razor`, `BbProgressIndicator.razor`).
  - Live v4 API reference: [`progress.txt`](https://blazorblueprintui.com/llms/components/progress.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Batch build/tests/browser checks pending coordinator execution; manual screen reader and physical-device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbProgress` (Primitive + Component) `Value`, `Max`, `GetValueLabel`, `role="progressbar"`, `aria-valuemin="0"`, `aria-valuemax`, `aria-valuenow`, `aria-valuetext`, `data-state` (`indeterminate` / `loading` / `complete`), `data-value`, `data-max` | None | `Progress` in `NetWasmBlueprint`: `Prop<double?> Value` (null or `NaN` = indeterminate), `Prop<double> Max = 100`, `Func<double, double, string>? GetValueLabel`. Emits `role="progressbar"`, `aria-valuemin="0"`, invariant `aria-valuemax`, clamped invariant `aria-valuenow` (omitted when indeterminate), `aria-valuetext`, `data-state`, `data-value`, and `data-max`. | TUnit determinate, indeterminate, clamping, and ARIA tests |
| `BbProgress` visual track, indicator fill, `IndicatorClass`, `Class`, `AdditionalAttributes` | None | `Prop<string> Size = "default"` (`"sm"` `h-1.5`, `"default"` `h-2`, `"lg"` `h-4`; unknown falls back to `"default"`), `Prop<string?> IndicatorClass`, and `Attributes` splatted onto `[data-slot=progress]` (`role="progressbar"`). Uses semantic `bg-primary/20` track and `bg-primary` indicator (replaced when `IndicatorClass` specifies a `bg-*` utility). Static `RootClasses`, `Classes`, `IndicatorClasses`, `GetIndicatorStyle`, `ComputePercentage`, `GetState`, `FormatLabel`, `NormalizeSize`, and `IsIndeterminate` helpers exposed. | TUnit size variants, attribute forwarding, and `IndicatorClass` override tests |
| `BbProgress` `ShowLabel`, `LabelFormat` | None | `Prop<bool> ShowLabel = false`, `Prop<string> LabelFormat = "{0}%"`. Renders `<span data-slot="progress-label">` with `tabular-nums` beside the track when determinate; omitted when indeterminate. Wrapper switches between `contents` and `flex w-full items-center gap-3` without remounting the track. | TUnit label formatting, reactive toggle, and indeterminate omission tests |

### Deliberate Kit-convention adaptations from Blueprint

- **Nullable `Value` by default for indeterminate support**: Exposes `Prop<double?> Value` (defaulting to `null` / indeterminate) directly on the styled `Progress` component, unifying Blueprint's Primitive indeterminate semantics with the styled component.
- **Logical width fill instead of physical `translateX`**: Uses inline `width: <pct>%` on `[data-slot=progress-indicator]` instead of `transform: translateX(-...)` so progress fills naturally from inline-start in both LTR and RTL without physical-direction transforms.
- **Reduced-motion indeterminate bar**: Uses pure Tailwind v4 utilities (`w-2/5 mx-auto animate-pulse motion-reduce:animate-none`) with zero custom CSS keyframes or JavaScript.
- **Semantic track token & size variants**: Uses Kit's `bg-primary/20` track with `h-2` default height (plus `"sm"` `h-1.5` and `"lg"` `h-4` string variants) and `Attributes` splatting instead of a separate `Class` parameter.
- **Clamped ARIA value**: Clamps `aria-valuenow` and `data-value` into `[0, SafeMax]` so out-of-range inputs remain ARIA-compliant.

## Registry and lifecycle

- **Registry entry**: `src/Components/Progress/component.json` (`name: "progress"`, `title: "Progress"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Progress` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Progress.nwui`.
- **State ownership & disposal**: Stateless reactive component driven solely by caller `Prop<T>` bindings; NetWasm.UI disposes attribute/branch effects automatically with the component scope. No JS interop, timers, or unmanaged handles.
- **Accessibility, RTL & motion**: Native `role="progressbar"` with `aria-valuemin`/`aria-valuemax`/`aria-valuenow`/`aria-valuetext`, logical start-aligned width growth in LTR and RTL, `motion-reduce:transition-none` and `motion-reduce:animate-none`, and semantic Kit color tokens (`bg-primary/20`, `bg-primary`, `text-muted-foreground`).

## Verification

Pending batch verification by coordinator (solution build, `dotnet nwui registry build`, TUnit + CLI consumer tests, and Playwright browser checks across Chromium, Firefox, and WebKit).

### Skipped / pending checks

- **Solution build, unit tests, CLI consumer install, and Playwright browser tests**: Deferred to batch verification run.
- **Manual screen reader & physical mobile device checks**: Pending.
