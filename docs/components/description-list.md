# DescriptionList

## Evidence

- **Scope**: `DescriptionList`, `DescriptionListItem`, `DescriptionListTerm`, `DescriptionListDetails` (installed as `@blueprint/descriptionlist`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` bundled catalog and `NwUi.Primitives`. No semantic `<dl>` description list family exists in NetWasm.UI.Kit. Decision: new standalone native NetWasmBlueprint registry component.
- **Blueprint source**: Native NetWasmBlueprint addition (not a Blazor Blueprint family); designed around Kit v0.2.0 conventions and WHATWG HTML5 `<dl>` / `<div>` / `<dt>` / `<dd>` semantics.
- **Licenses**: MIT-licensed clean-room native NetWasm.UI implementation with zero custom JavaScript.
- **Missing evidence**: Build, TUnit, registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `DescriptionList` root `<dl>` with orientation, visual variant, and column layout | None | `DescriptionList` in `NetWasmBlueprint`: `<dl data-slot="description-list" data-orientation="..." data-variant="..." data-columns="...">`. Props: `Prop<string> Orientation = "vertical"` (`"vertical" \| "horizontal"`), `Prop<string> Variant = "default"` (`"default" \| "striped" \| "bordered"`), `Prop<int> Columns = 1` (`1`, `2`, `3`; out-of-range normalizes to `1`), `Slot? ChildContent`, `Attributes`. Provides reactive `LayoutContext` to descendant items. Static `Classes(variant, columns)` and normalizers exposed. | TUnit defaults, variants, columns, reactive context, attributes |
| `DescriptionListItem` valid HTML5 `<div>` wrapper grouping `<dt>` and `<dd>` inside `<dl>` | None | `DescriptionListItem`: `<div data-slot="description-list-item" data-orientation="..." data-variant="...">`. Subscribes to `DescriptionList.LayoutContext` so orientation, variant, and column chrome update reactively without remounting children. Works standalone with `"vertical"` / `"default"` defaults if no `DescriptionList` ancestor exists. Static `Classes(orientation, variant, columns)` exposed. | TUnit context propagation, standalone usage, reactive updates |
| `DescriptionListTerm` semantic `<dt>` label | None | `DescriptionListTerm`: `<dt data-slot="description-list-term">` with `text-sm font-medium text-muted-foreground`, `Slot? ChildContent`, and `Attributes` forwarding. Constant `Classes` exposed. | TUnit tag, classes, attribute forwarding |
| `DescriptionListDetails` semantic `<dd>` value | None | `DescriptionListDetails`: `<dd data-slot="description-list-details">` with `text-sm text-foreground`, `Slot? ChildContent`, and `Attributes` forwarding. Spans columns 2–3 in horizontal orientation via parent selector. Constant `Classes` exposed. | TUnit tag, classes, attribute forwarding |

## Registry and lifecycle

- **Registry entry**: `src/Components/DescriptionList/component.json` (`name: "descriptionlist"`, `title: "DescriptionList"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/DescriptionList` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `DescriptionList.nwui`, `DescriptionListItem.nwui`, `DescriptionListTerm.nwui`, `DescriptionListDetails.nwui`.
- **State ownership & disposal**: `DescriptionList` provides a scoped `LayoutContext` wrapping reactive `Orientation`, `Variant`, and `Columns` getters. `DescriptionListItem` reads those getters inside its attribute/class bindings so parent signal changes patch items in place with zero manual subscriptions or cleanup handles.
- **Accessibility & presentation**: Valid HTML5 `<dl>` > `<div>` > `<dt>` + `<dd>` structure recognized natively by screen readers, responsive horizontal-to-vertical stacking on small viewports (`grid-cols-1 sm:grid-cols-3`), RTL-automatic CSS Grid/Flexbox with zero physical left/right utilities, and semantic Tailwind theme tokens (`text-foreground`, `text-muted-foreground`, `border-border`, `bg-card`, `bg-muted/40`).

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification across Batch 1.
