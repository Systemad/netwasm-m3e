# Breadcrumb

## Evidence

- **Scope**: `Breadcrumb`, `BreadcrumbList`, `BreadcrumbItem`, `BreadcrumbLink`, `BreadcrumbPage`, `BreadcrumbSeparator`, `BreadcrumbEllipsis` (installed as `@blueprint/breadcrumb`).
- **Status**: Implemented; awaiting batch build, unit, CLI consumer, and browser verification.
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `breadcrumb` entry exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Breadcrumb) (`BbBreadcrumb.razor`, `BbBreadcrumbList.razor`, `BbBreadcrumbItem.razor`, `BbBreadcrumbLink.razor`, `BbBreadcrumbPage.razor`, `BbBreadcrumbSeparator.razor`, `BbBreadcrumbEllipsis.razor`).
  - Live v4 API reference: [`breadcrumb.txt`](https://blazorblueprintui.com/llms/components/breadcrumb.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with inline SVG icons and no copied assets or custom JavaScript.
- **Missing evidence**: Batch build, unit tests, CLI install tests, Playwright browser checks, axe-core scans, manual screen reader verification, and physical mobile device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbBreadcrumb` root `<nav aria-label="breadcrumb">` | None | `Breadcrumb` in `NetWasmBlueprint`: `<nav data-slot="breadcrumb" aria-label="breadcrumb">` with `Slot? ChildContent` and `Attributes` forwarded to `<nav>` (allowing `aria-label` override). | TUnit landmark, ARIA override & attribute forwarding |
| `BbBreadcrumbList` list wrapper | None | `BreadcrumbList`: `<ol data-slot="breadcrumb-list">` with `BreadcrumbList.Classes`, `Slot? ChildContent`, and `Attributes` forwarded to `<ol>`. | TUnit ordered list & attribute forwarding |
| `BbBreadcrumbItem` list item (`<li>`) | None | `BreadcrumbItem`: `<li data-slot="breadcrumb-item">` with `BreadcrumbItem.Classes`, `Slot? ChildContent`, and `Attributes` forwarded to `<li>`. | TUnit markup & attribute forwarding |
| `BbBreadcrumbLink` navigable link (`Href`) | None | `BreadcrumbLink`: `<a data-slot="breadcrumb-link">` with reactive `Prop<string?> Href` (omits `href` when null/whitespace), `BreadcrumbLink.Classes` (reusable on NetWasm `<Link>`), `Slot? ChildContent`, and `Attributes` forwarded to `<a>`. | TUnit `Href` binding, reactive updates, empty `Href`, & attribute forwarding |
| `BbBreadcrumbPage` current page indicator (`role="link"`, `aria-disabled="true"`, `aria-current="page"`) | None | `BreadcrumbPage`: `<span data-slot="breadcrumb-page" role="link" aria-disabled="true" aria-current="page">` with `BreadcrumbPage.Classes`, `Slot? ChildContent`, and `Attributes` forwarded to `<span>`. | TUnit ARIA contract & attribute forwarding |
| `BbBreadcrumbSeparator` visual separator (`role="presentation"`, `aria-hidden="true"`, default chevron or custom `ChildContent`) | None | `BreadcrumbSeparator`: `<li data-slot="breadcrumb-separator" role="presentation" aria-hidden="true">` using `@render(ChildContent) { <svg class="rtl:rotate-180">...</svg> }` with `BreadcrumbSeparator.Classes`, `Slot? ChildContent`, and `Attributes` forwarded to `<li>`. | TUnit default RTL-aware chevron, custom `ChildContent`, ARIA & attribute forwarding |
| `BbBreadcrumbEllipsis` collapsed items indicator (`role="presentation"`, `aria-hidden="true"`, `sr-only` "More" label) | None | `BreadcrumbEllipsis`: `<span data-slot="breadcrumb-ellipsis" role="presentation" aria-hidden="true">` with default inline 3-dot SVG (or optional `ChildContent`), `<span class="sr-only">` driven by `Prop<string> Label = "More"`, `BreadcrumbEllipsis.Classes`, and `Attributes` forwarded to `<span>`. | TUnit default SVG, `sr-only` label, reactive `Label`, & custom icon |

### Deliberate Kit-convention adaptations from Blueprint

- **Explicit `<BreadcrumbList>` `<ol>` element**: Blazor Blueprint rendered `<ol>` inside `BbBreadcrumb` and used `BbBreadcrumbList` solely as a `CascadingValue` wrapper for Blazor's render-cycle `AutoSeparator` counter. Following shadcn/ui and Kit v0.2.0 composition, `Breadcrumb` renders `<nav>` and `BreadcrumbList` renders `<ol>`, allowing direct attribute/class forwarding on `<ol>` and predictable explicit `<BreadcrumbSeparator />` placement under fine-grained reactive updates (`@if` / `@foreach`) without mutable render counters.
- **Zero extra icon dependency**: Inline chevron and ellipsis `<svg>` fallbacks eliminate any `NwUi.Icons` NuGet dependency while still allowing callers to supply custom icon `ChildContent`. The default chevron applies `rtl:rotate-180` so direction mirrors automatically under `dir="rtl"`.
- **Native `<a href>` on `BreadcrumbLink`**: Works uniformly for both in-app paths and external URLs without coupling to a router, while omitting `href` when `Href` is null or whitespace. Callers using NetWasm's `<Link>` component can apply `BreadcrumbLink.Classes`.
- **Localized label via prop instead of `IBbLocalizer`**: `Breadcrumb` allows overriding `aria-label` via `Attributes` and `BreadcrumbEllipsis` exposes `Prop<string> Label = "More"`.
- **Attributes instead of separate `Class` parameter**: Matches Kit v0.2.0 (`@attributes="Attributes"`).

## Registry and lifecycle

- **Registry entry**: `src/Components/Breadcrumb/component.json` (`name: "breadcrumb"`, `title: "Breadcrumb"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Breadcrumb` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Breadcrumb.nwui`, `BreadcrumbList.nwui`, `BreadcrumbItem.nwui`, `BreadcrumbLink.nwui`, `BreadcrumbPage.nwui`, `BreadcrumbSeparator.nwui`, `BreadcrumbEllipsis.nwui`.
- **State ownership & disposal**: Stateless semantic wrappers with reactive `Prop<T>` bindings (`BreadcrumbLink.Href`, `BreadcrumbEllipsis.Label`) and scoped fallback slots automatically disposed by NetWasm.UI. Zero custom JS, zero unmanaged handles.
- **Accessibility & presentation**: Semantic `<nav aria-label="breadcrumb">` landmark and `<ol>` list, `aria-current="page"` and `aria-disabled="true"` on `BreadcrumbPage`, `role="presentation" aria-hidden="true"` on decorative separators and ellipsis, `sr-only` text on ellipsis, `focus-visible:ring-2 focus-visible:ring-ring` focus indicator on links, `rtl:rotate-180` chevron mirroring, and semantic Tailwind tokens (`text-muted-foreground`, `text-foreground`, `ring-ring`) for light/dark themes.

## Verification

Pending batch verification run across all Batch 1 components:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Pending |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Pending |
| Unit & manifest tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | Pending |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | Pending |
