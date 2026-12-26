# Kbd

## Evidence

- **Scope**: `Kbd`, `KbdGroup` (installed as `@blueprint/kbd`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`) bundled catalog and `NwUi.Primitives`. No `kbd` or keyboard shortcut display primitive exists in the 29 bundled Kit families. Decision: new standalone native NetWasmBlueprint registry family.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Kbd) (`BbKbd.razor`).
  - Live v4 API reference: [`kbd.txt`](https://blazorblueprintui.com/llms/components/kbd.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI with zero custom JavaScript.
- **Missing evidence**: Batch build, TUnit, CLI registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbKbd` semantic `<kbd>` keycap display with `sm`, `default`, and `lg` size variants and custom content | None | `Kbd` in `NetWasmBlueprint`: `<kbd data-slot="kbd" data-size="...">@render(ChildContent)</kbd>`. Props: `Prop<string> Size = "default"` (`"sm" \| "default" \| "lg"`), `Slot? ChildContent`, `Attributes`. Static `Classes(size)` and `NormalizeSize(size)` exposed. Styled with semantic Kit tokens (`bg-muted`, `text-muted-foreground`, `border-border`, `shadow-xs`). | TUnit defaults, size variants, unknown size fallback, custom content, attribute forwarding, reactive updates |
| Grouped key combination container | None | `KbdGroup` in `NetWasmBlueprint`: `<kbd data-slot="kbd-group" class="inline-flex items-center gap-1">@render(ChildContent)</kbd>`. Props: `Slot? ChildContent`, `Attributes`. Static `Classes` constant exposed. Composes multi-key shortcuts cleanly in LTR and RTL. | TUnit grouping, separators, attribute forwarding, 20 lifecycle cycles |

## Registry and lifecycle

- **Registry entry**: `src/Components/Kbd/component.json` (`name: "kbd"`, `title: "Kbd"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Kbd` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Kbd.nwui`, `KbdGroup.nwui`.
- **State ownership & disposal**: Stateless presentational components with zero mutable state, timers, or JavaScript interop. Reactive `Size` bindings dispose automatically with the component scope.
- **Accessibility & presentation**: Uses native HTML `<kbd>` elements (including nested `<kbd>` for key combinations per HTML Living Standard), semantic Kit theme tokens (`bg-muted`, `text-muted-foreground`, `border-border`), `select-none pointer-events-none` on keycaps, and 100% logical Tailwind v4 utilities.

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification.
