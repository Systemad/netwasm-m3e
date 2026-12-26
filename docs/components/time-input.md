# TimeInput

## Evidence

- **Scope**: `TimeInput` (installed as `@blueprint/timeinput`).
- **Status**: Implemented; pending batch solution build, unit tests, CLI consumer install verification, and Playwright browser checks.
- **Kit coverage**: Checked `dotnet nwui list` on `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). Kit ships `Input` (`<input>`) without a dedicated time-of-day wrapper or time constraint API; no `timeinput` entry exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/TimeInput) (`BbTimeInput.razor`).
  - Live v4 API reference: [`time-input.txt`](https://blazorblueprintui.com/llms/components/time-input.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Batch build/tests/browser checks pending coordinator execution; manual screen reader and physical-device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbTimeInput` time-of-day input with `Value`, `ValueChanged`, `MinTime`, `MaxTime`, step, `Disabled`, validation integration, and Kit-matching input styling | None (Kit has generic `Input` only) | `TimeInput` in `NetWasmBlueprint`: native `<input type="time" data-slot="time-input">` styled with Kit `Input` tokens, `Prop<string> Size = "default"` (`"sm"` / `"default"` / `"lg"`), controlled `Signal<string?>? Value`, uncontrolled `string? DefaultValue`, `Field<string>? Field`, `Action<string?>? OnValueChange`, `Prop<string?> Min`, `Prop<string?> Max`, `Prop<string?> Step`, `Prop<bool> Disabled = false`, `Prop<bool> Invalid = false`, and `Attributes` splatted onto the `<input>`. | TUnit default, size variants, controlled/uncontrolled, `Field<string>`, min/max/step, disabled/invalid, and lifecycle tests |

### Deliberate Kit-convention adaptations from Blueprint

- **Native `<input type="time">` with zero JavaScript**: Uses the platform's native `<input type="time">` control instead of JS-coordinated custom spinbuttons and popover pickers, giving built-in locale 12/24-hour formatting, keyboard editing, mobile pickers, and zero runtime JS overhead.
- **String `HH:mm` / `HH:mm:ss` value model**: Uses `Signal<string?>? Value`, `string? DefaultValue`, and `Field<string>? Field` matching native `<input type="time">` values without pulling `CultureInfo` or date/time formatters into WebAssembly.
- **Native NetWasm.UI `Form` / `Field<string>` integration**: Applies `Html.FieldAttributes(Field)` and composes `Field.ShowError` with `Invalid` for `aria-invalid="true"` and `aria-describedby` wiring.
- **Deduplicated `OnInput` + `OnChange` handling**: Listens to both `input` and `change` events while suppressing duplicate `OnValueChange` invocations when the committed value matches the current value.

## Registry and lifecycle

- **Registry entry**: `src/Components/TimeInput/component.json` (`name: "timeinput"`, `title: "TimeInput"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/TimeInput` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `TimeInput.cs`.
- **State ownership & disposal**: Supports controlled (`Value`), form-bound (`Field`), and uncontrolled (`DefaultValue`) modes; NetWasm.UI disposes reactive attribute and listener bindings automatically with the component scope. No JS interop, timers, or unmanaged handles.
- **Accessibility, RTL & motion**: Native `<input type="time">` semantics, `aria-invalid="true"` when invalid or when `Field.ShowError` is active, `disabled` attribute and `data-disabled="true"` when disabled, logical Tailwind v4 utilities only, and Kit semantic tokens (`border-input`, `focus-visible:ring-ring/50`, `aria-invalid:border-destructive`).

## Verification

Pending batch verification by coordinator (solution build, `dotnet nwui registry build`, TUnit + CLI consumer tests, and Playwright browser checks across Chromium, Firefox, and WebKit).

### Skipped / pending checks

- **Solution build, unit tests, CLI consumer install, and Playwright browser tests**: Deferred to batch verification run.
- **Manual screen reader & physical mobile device checks**: Pending.
