# Spinner

## Evidence

- **Scope**: `Spinner` (installed as `@blueprint/spinner`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`) bundled catalog and `NwUi.Primitives`. No `spinner` or circular activity indicator exists in the 29 bundled Kit families. Decision: new standalone native NetWasmBlueprint registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Spinner) (`BbSpinner.razor`).
  - Live v4 API reference: [`spinner.txt`](https://blazorblueprintui.com/llms/components/spinner.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI with zero custom JavaScript.
- **Missing evidence**: Batch build, TUnit, CLI registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbSpinner` animated SVG circular loading indicator with `role="status"`, size variants, accessible label, and custom class/color forwarding | None | `Spinner` in `NetWasmBlueprint`: `<span role="status" data-slot="spinner" data-size="...">` containing an inline `<svg aria-hidden="true" class="size-full animate-spin motion-reduce:animate-none">` (subtle track circle + foreground arc) and `<span class="sr-only">@(Label.Value)</span>`. Props: `Prop<string> Size = "default"` (`"xs" \| "sm" \| "default" \| "lg" \| "xl"`), `Prop<string> Label = "Loading..."`, `Attributes`. Inherits `currentColor` so color utilities (e.g., `text-primary`) and button foreground colors apply automatically without contrast conflicts. Static `Classes(size)` and `NormalizeSize(size)` exposed. | TUnit defaults, all five size presets, unknown size fallback, custom label, attribute/class forwarding, reactive updates, 20 lifecycle cycles |

## Registry and lifecycle

- **Registry entry**: `src/Components/Spinner/component.json` (`name: "spinner"`, `title: "Spinner"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Spinner` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Spinner.nwui`.
- **State ownership & disposal**: Stateless reactive component driven solely by `Size` and `Label` props; all attribute and text bindings are disposed automatically by NetWasm.UI with the component scope. Zero JavaScript interop or timers.
- **Accessibility, RTL & motion**: Exposes `role="status"` on the root wrapper, marks the decorative SVG `aria-hidden="true"`, provides customizable `<span class="sr-only">` status text (defaulting to `"Loading..."`), uses `animate-spin motion-reduce:animate-none` to respect `prefers-reduced-motion`, and uses purely logical/size Tailwind v4 utilities.

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification.
