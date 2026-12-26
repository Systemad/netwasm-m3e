# Stepper

## Evidence

- **Scope**: `Stepper`, `Step` (installed as `@blueprint/stepper`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` bundled catalog and `NwUi.Primitives`. No multi-step progress indicator exists in NetWasm.UI.Kit. Decision: new standalone native NetWasmBlueprint registry component.
- **Blueprint source**: Inspired by Blazor Blueprint `BbStepper` / `BbStep` (`https://blazorblueprintui.com/llms/components/stepper.txt`), adapted to NetWasm.UI's reactive `Signal<int>` + scoped `Context` model with zero custom JavaScript.
- **Licenses**: MIT-licensed clean-room native NetWasm.UI implementation with zero custom JavaScript.
- **Missing evidence**: Build, TUnit, registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `Stepper` root `<ol>` with orientation, clickable mode, and controlled/uncontrolled active step | None | `Stepper` in `NetWasmBlueprint`: `<ol data-slot="stepper" data-orientation="..." aria-label="Progress">`. Props/properties: `Signal<int>? ActiveStep`, `int DefaultActiveStep = 0`, `Action<int>? OnActiveStepChange`, `Prop<string> Orientation = "horizontal"` (`"horizontal" \| "vertical"`), `Prop<bool> Clickable = false`, `Slot? ChildContent`, `Attributes`. Provides scoped `StepperContext` to child `Step` items. Static `NormalizeOrientation` and `Classes` exposed. | TUnit defaults, controlled/uncontrolled signals, orientation, callbacks |
| `Step` list item `<li>` with derived/overridden state, checkmark SVG, clickable trigger, and active content | None | `Step` in `NetWasmBlueprint`: `<li data-slot="step" data-state="completed\|active\|upcoming\|error" aria-current="step">`. Props/properties: `int Index`, `Prop<string?> Title`, `Prop<string?> Description`, `Prop<string?> Status` (`"completed" \| "active" \| "upcoming" \| "error"` override), `Prop<bool> Disabled = false`, `Slot? Icon`, `Slot? ChildContent`, `Attributes`. Renders inline checkmark `<svg>` when completed (unless custom `Icon` is supplied), `(Index + 1)` otherwise; renders `<button type="button">` when parent `Clickable` is true and `Disabled` is false; renders `ChildContent` while active. Static normalizer and class helpers exposed. | TUnit state derivation, status override, checkmark SVG, clickable/disabled behavior, active content, reactive updates |

## Registry and lifecycle

- **Registry entry**: `src/Components/Stepper/component.json` (`name: "stepper"`, `title: "Stepper"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Stepper` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Stepper.nwui`, `Step.nwui`.
- **State ownership & disposal**: `Stepper` owns an internal uncontrolled `Signal<int>` initialized from `DefaultActiveStep` when `ActiveStep` is null, and provides a scoped `StepperContext` whose getters read reactive signals directly. `Step` reads the context inside attribute/content bindings so active step, orientation, and clickable toggles update in place with zero manual subscriptions or cleanup handles.
- **Accessibility & presentation**: Semantic `<ol aria-label="Progress">` and `<li>` structure, `aria-current="step"` on the active step, screen-reader-only state text (`Completed`, `Current step`, `Error`, `Upcoming`) so state is never conveyed by color alone, native `<button type="button">` triggers with focus rings when clickable and enabled, `aria-hidden="true"` on decorative connectors and icons, and pure logical Tailwind CSS (`ms-11`, `me-3`, `start-[15px]`, `text-start`) for automatic RTL mirroring.

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification.
