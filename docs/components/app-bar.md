# AppBar

## Evidence

- **Scope**: `AppBar` (installed as `@blueprint/appbar`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` bundled catalog and `NwUi.Primitives`. No `appbar` family or mobile top-header bar component exists in NetWasm.UI.Kit. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/AppBar) (`BbAppBar.razor`).
  - Live v4 API reference: [`app-bar.txt`](https://blazorblueprintui.com/llms/components/app-bar.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with an inline RTL-aware SVG arrow and zero extra dependencies or custom JavaScript.
- **Missing evidence**: Build, TUnit, registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbAppBar` root `<header>` (`z-30 w-full`, `Sticky`, `SafeArea`, `Class`, `AdditionalAttributes`) | None | `AppBar` in `NetWasmBlueprint`: `<header data-slot="app-bar" data-position="..." data-variant="...">` with `@prop string Position = "sticky"` (`"sticky"`, `"fixed"`, `"static"`), `@prop string Variant = "default"` (`"default"`, `"bordered"`, `"elevated"`, `"transparent"`), `@prop bool SafeArea = true`, and `Attributes` splatted onto `<header>`. Static `AppBar.Classes(...)` exposed. | TUnit defaults, position/variant normalization, safe area, attributes |
| `Title` (`string?`) and `Description` (`string?`) truncated inside expanding title area | None | `@prop string? Title;` and `@prop string? Subtitle;` rendered in `<div data-slot="app-bar-title">` and `<div data-slot="app-bar-subtitle">` with `truncate` when `TitleContent` is null and the respective string is non-whitespace. | TUnit title/subtitle rendering, whitespace omission, reactive updates |
| `TitleContent` (`RenderFragment?`) replacing title and description | None | `Slot? TitleContent` takes precedence over `Title` and `Subtitle` inside `<div data-slot="app-bar-title-group">`. | TUnit `TitleContent` precedence |
| `LeadingContent` (`RenderFragment?`) replacing back button | None | `Slot? Leading` rendered in `<div data-slot="app-bar-leading">`. Takes precedence over `ShowBackButton`. | TUnit `Leading` precedence over `ShowBackButton` |
| `ShowBack`, `BackLabel`, `OnBack` with 44px touch target and RTL-mirrored arrow | None | `@prop bool ShowBackButton = false;`, `@prop string BackAriaLabel = "Go back";`, `Action? OnBack`. Renders `<button type="button" data-slot="app-bar-back">` (`min-h-[44px] min-w-[44px]`) with an inline `<svg class="size-5 rtl:rotate-180">` arrow and zero icon package dependency. | TUnit back button click, custom/blank `BackAriaLabel`, RTL arrow class |
| `Actions` (`RenderFragment?`) non-shrinking trailing container | None | `Slot? Actions` rendered in `<div data-slot="app-bar-actions" class="flex shrink-0 items-center gap-1">` only when set. | TUnit actions slot rendering |
| Supplementary header content | None | Added optional `Slot? ChildContent` rendered inside `<div data-slot="app-bar-content">` below the primary bar row (for sub-navigation, search bars, or filters). | TUnit `ChildContent` rendering alone and with main row |

### Deliberate Kit-convention adaptations from Blueprint

- **Named props aligned to Kit and cross-framework ergonomics**: Uses `Subtitle` (Blueprint: `Description`), `Leading` (Blueprint: `LeadingContent`), `ShowBackButton` (Blueprint: `ShowBack`), `BackAriaLabel` (Blueprint: `BackLabel`), `Position` (`"sticky" | "fixed" | "static"` replacing boolean `Sticky`), and `Variant` (`"default" | "bordered" | "elevated" | "transparent"`).
- **Zero extra NuGet dependencies**: Renders the back arrow as an inline `<svg>` with `rtl:rotate-180` and native `<button type="button">` styled with Kit semantic tokens instead of requiring `NwUi.Icons` or a Kit `Button` dependency.
- **Attributes instead of separate `Class` parameter**: Matches Kit v0.2.0 (`@attributes="Attributes"`), where callers pass `class="..."` and HTML attributes together onto `<header>`.
- **Fallback normalization**: Unknown `Position` values normalize to `"sticky"`, unknown `Variant` values normalize to `"default"`, and blank `BackAriaLabel` falls back to `"Go back"`.

## Registry and lifecycle

- **Registry entry**: `src/Components/AppBar/component.json` (`name: "appbar"`, `title: "AppBar"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/AppBar` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `AppBar.nwui`.
- **State ownership & disposal**: Stateless template component driven by reactive `Prop<T>` inputs (`Title`, `Subtitle`, `ShowBackButton`, `BackAriaLabel`, `Position`, `Variant`, `SafeArea`), `Action? OnBack`, and `Slot?` projections (`Leading`, `TitleContent`, `Actions`, `ChildContent`). No timers, unmanaged handles, or custom JavaScript.
- **Accessibility & presentation**: Semantic `<header>` landmark, native `<button type="button">` back control with 44×44px minimum touch target and `aria-label`, `aria-hidden="true"` decorative back arrow with `rtl:rotate-180`, focus-visible ring, logical CSS utilities only, and semantic Tailwind theme tokens.

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification across Batch 2.
