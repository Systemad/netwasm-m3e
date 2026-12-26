# BottomNav

## Evidence

- **Scope**: `BottomNav` and `BottomNavItem` (installed as `@blueprint/bottomnav`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` bundled catalog and `NwUi.Primitives`. No `bottomnav` family or mobile bottom tab bar exists in NetWasm.UI.Kit. Decision: new standalone compound registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/BottomNav) (`BbBottomNav.razor`, `BbBottomNavItem.razor`).
  - Live v4 API reference: [`bottom-nav.txt`](https://blazorblueprintui.com/llms/components/bottom-nav.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with zero extra dependencies or custom JavaScript.
- **Missing evidence**: Build, TUnit, registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbBottomNav` root `<nav>` landmark (`aria-label`, `Fixed`, `SafeArea`, `Value`, `ValueChanged`, `Class`, `AdditionalAttributes`) | None | `BottomNav` in `NetWasmBlueprint`: `<nav data-slot="bottom-nav" aria-label="Bottom navigation" data-variant="..." data-position="..." data-show-labels="...">` with controlled `Signal<string?>? Value`, uncontrolled `string? DefaultValue`, `Action<string>? OnValueChange`, `@prop string Variant = "default"` (`"default"`, `"floating"`), `@prop string Position = "fixed"` (`"fixed"`, `"sticky"`, `"static"`), `@prop bool ShowLabels = true`, `@prop bool SafeArea = true`, and `Attributes` splatted last (allowing callers to override `aria-label`). | TUnit defaults, variants, positions, controlled & uncontrolled selection, external signal updates, `OnValueChange` deduplication |
| `CascadingValue` sharing active selection with items | None | Internal `BottomNav.NavContext` via `Provide` / `Use` propagating reactive `ActiveValue`, `ShowLabels`, and `Select(string)`. | TUnit reactive item active-state updates across parent and children |
| `BbBottomNavItem` button mode (`<button type="button">`, `Value`, `Label`, `Icon`, `Disabled`, `OnClick`) | None | `BottomNavItem` in `NetWasmBlueprint`: renders `<button type="button" data-slot="bottom-nav-item" data-state="active\|inactive" aria-pressed="true\|false">` when `Href` is unset; adds `disabled` and `data-disabled` when disabled; invokes parent selection then `OnClick` (even when already active). | TUnit button rendering, `aria-pressed`, `data-state`, `disabled`, `OnClick` invocation |
| `BbBottomNavItem` link mode (`<a href>`, `aria-current="page"`, disabled `aria-disabled="true"`, `tabindex="-1"`, prevented click) | None | Renders `<a data-slot="bottom-nav-item" href="..." data-state="active\|inactive">` when `Href` is non-empty, setting `aria-current="page"` when active, `aria-disabled="true"` and `tabindex="-1"` when disabled, and calling `DomEvent.PreventDefault()` on disabled clicks. | TUnit link rendering, `aria-current`, disabled `PreventDefault`, reactive `Href` toggle |
| Badges and label visibility | None | Added `Prop<string?> Badge` (styled pill badge) and `Slot? BadgeContent` (custom badge markup) on `BottomNavItem`, plus `@prop bool ShowLabels = true` on `BottomNav` (switches label `<span>` to `sr-only` when `false` to preserve accessible names). | TUnit string badge, custom badge slot, `ShowLabels` `sr-only` behavior |

### Deliberate Kit-convention adaptations from Blueprint

- **Kit controlled/uncontrolled pattern**: Uses `Signal<string?>? Value`, `string? DefaultValue`, and `Action<string>? OnValueChange` matching Kit v0.2.0 (`Select`, `Tabs`) rather than Blazor `@bind-Value` / `EventCallback<string>`. External writes to `Value` update the UI without re-firing `OnValueChange`.
- **Distinct button vs. link active semantics**: Emits `aria-current="page"` on active `<a href>` destinations and `aria-pressed="true"|"false"` on `<button type="button">` destinations, plus `data-state="active"|"inactive"` on both for uniform styling and testing.
- **Position and surface variants**: Replaces boolean `Fixed` with `@prop string Position = "fixed"` (`"fixed" | "sticky" | "static"`) and adds `@prop string Variant = "default"` (`"default" | "floating"`) plus `@prop bool ShowLabels = true`.
- **Non-throwing standalone item**: Matches NetWasmBlueprint's Kit convention (`AvatarFallback`, `DescriptionListItem`) by rendering safely in an inactive default state if a `BottomNavItem` is mounted outside a `BottomNav`, rather than throwing `InvalidOperationException`.
- **Accessible icon-only mode**: When `ShowLabels` is `false`, `BottomNavItem` keeps the `<span data-slot="bottom-nav-label">` in the DOM with `sr-only` instead of removing it so every destination retains an accessible name.

## Registry and lifecycle

- **Registry entry**: `src/Components/BottomNav/component.json` (`name: "bottomnav"`, `title: "BottomNav"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/BottomNav` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `BottomNav.nwui`, `BottomNavItem.cs`.
- **State ownership & disposal**: `BottomNav` owns an internal `Signal<string?>` only when `Value` is omitted and provides a lightweight `NavContext` through NetWasm.UI's scoped context tree. No timers, global listeners, or custom JavaScript.
- **Accessibility & presentation**: Semantic `<nav>` landmark with default `"Bottom navigation"` label (overridable via `aria-label`), native `<a>` and `<button type="button">` tab stops with 56px minimum height and 44px minimum width, focus-visible ring, logical CSS utilities (`-end-2.5`, `inset-x-0`), and semantic Tailwind theme tokens.

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification across Batch 2.
