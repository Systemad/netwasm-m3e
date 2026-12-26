# NavTabs

## Evidence

- **Scope**: `NavTabs`, `NavTab` (installed as `@blueprint/navtabs`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` bundled catalog and `NwUi.Primitives`. Kit provides `Tabs` (panel-switching `role="tablist"` / `role="tab"` / `role="tabpanel"` built on `NwUi.Primitives.Tabs`), whereas navigation tabs represent a semantic `<nav>` of links (`<a>` with `aria-current="page"`) or stateful navigation buttons without tabpanel semantics. Decision: new standalone native NetWasmBlueprint registry component styled to pair seamlessly with Kit's `Tabs` and NetWasm.UI routing.
- **Blueprint source**: Native NetWasmBlueprint addition (not a named Blazor Blueprint family); designed around Kit v0.2.0 styling tokens, semantic `<nav>` / `<a>` / `<button>` markup, and NetWasm.UI `Router.Current` integration.
- **Licenses**: MIT-licensed clean-room native NetWasm.UI implementation with zero custom JavaScript.
- **Missing evidence**: Build, TUnit, registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `NavTabs` semantic `<nav>` container with visual variant, orientation, size, and optional selection state | None (Kit `Tabs` is panel-oriented `role="tablist"`) | `NavTabs` in `NetWasmBlueprint`: `<nav data-slot="nav-tabs" aria-label="Navigation tabs" data-variant="..." data-orientation="..." data-size="...">`. Props: `Prop<string> Variant = "underline"` (`"underline" \| "pill"`), `Prop<string> Orientation = "horizontal"` (`"horizontal" \| "vertical"`), `Prop<string> Size = "default"` (`"sm" \| "default" \| "lg"`), `Signal<string?>? Value`, `string? DefaultValue`, `Action<string>? OnValueChange`, `Slot? ChildContent`, `Attributes`. Provides reactive `NavTabsContext` to descendant `NavTab` items. Static `Classes(variant, orientation)` and normalizers exposed. | TUnit defaults, variants, orientations, controlled/uncontrolled selection, reactive context, attribute forwarding |
| `NavTab` link (`<a>`) or button (`<button type="button">`) item with active indicator, icons, badges, and disabled state | None | `NavTab` in `NetWasmBlueprint`: renders `<a data-slot="nav-tab" ...>` when `Href` is non-whitespace at build time, or `<button type="button" data-slot="nav-tab" ...>` otherwise. Props: `Prop<string?> Value`, `Prop<string?> Href`, `Prop<bool?> Active`, `Prop<bool> Exact = false`, `Prop<bool> Disabled = false`, `Slot? Icon`, `Slot? Badge`, `Slot? ChildContent`, `Action? OnClick`, `Attributes`. Active precedence: explicit `Active` -> parent `NavTabs` active value matching `Value` -> `Router.Current?.IsActive(href, Exact.Value)` -> `false`. Sets `data-state="active" \| "inactive"` and `aria-current="page"` when active. Intercepts plain in-app path clicks via `Router.Current.Navigate` when enabled; blocks click, selection, and navigation when `Disabled` is true. Static `Classes(variant, orientation, size, active, disabled)` exposed. | TUnit link/button modes, explicit/signal/router active resolution, disabled blocking, slots, standalone usage, reactive updates, 20 lifecycle cycles |

## Registry and lifecycle

- **Registry entry**: `src/Components/NavTabs/component.json` (`name: "navtabs"`, `title: "NavTabs"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/NavTabs` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `NavTabs.nwui`, `NavTab.cs`.
- **State ownership & disposal**: `NavTabs` provides a scoped `NavTabsContext` wrapping reactive `Variant`, `Orientation`, `Size`, and active value getters plus a selection callback. `NavTab` reads those getters inside its attribute and class bindings so parent signal changes and `Router.Current` navigations patch items in place with zero manual subscriptions or cleanup handles.
- **Accessibility & presentation**: Semantic `<nav aria-label="Navigation tabs">` (overridable via caller attributes) with direct `<a>` or `<button type="button">` children, `aria-current="page"` on active items, `disabled` on disabled buttons, `aria-disabled="true"` + `tabindex="-1"` + `pointer-events-none opacity-50` on disabled links, decorative `aria-hidden="true"` icon wrapper, 100% logical Tailwind utilities (`border-s-2`, `rounded-e-md`, `text-start`, `justify-start`) that mirror automatically in RTL, and semantic Kit theme tokens (`bg-muted`, `bg-background`, `bg-accent`, `text-foreground`, `text-muted-foreground`, `border-border`, `border-primary`, `ring-ring`).

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification across Batch 2.
