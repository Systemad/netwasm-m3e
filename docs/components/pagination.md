# Pagination

## Evidence

- **Scope**: `Pagination`, `PaginationContent`, `PaginationItem`, `PaginationLink`, `PaginationPrevious`, `PaginationNext`, `PaginationEllipsis` (installed as `@blueprint/pagination`).
- **Status**: Implemented; awaiting batch build, unit, CLI consumer, and browser verification.
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `pagination` entry exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Live v4 API reference: [`pagination.txt`](https://blazorblueprintui.com/llms/components/pagination.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with inline SVG icons and no copied assets or custom JavaScript.
- **Missing evidence**: Batch build, unit tests, CLI install tests, Playwright browser checks, axe-core scans, manual screen reader verification, and physical mobile device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbPagination` root `<nav role="navigation" aria-label="pagination">` | None | `Pagination` in `NetWasmBlueprint`: `<nav role="navigation" aria-label="pagination" data-slot="pagination">` with `Pagination.Classes`, `Slot? ChildContent`, and `Attributes` forwarded to `<nav>`. | TUnit landmark, ARIA override & attribute forwarding |
| `BbPaginationContent` list wrapper (`<ul>`) | None | `PaginationContent`: `<ul data-slot="pagination-content" class="flex flex-row items-center gap-1">` with `PaginationContent.Classes`, `Slot? ChildContent`, and `Attributes` forwarded to `<ul>`. | TUnit list markup & attribute forwarding |
| `BbPaginationItem` list item (`<li>`) | None | `PaginationItem`: `<li data-slot="pagination-item">` with `Slot? ChildContent` and `Attributes` forwarded to `<li>`. | TUnit item markup & attribute forwarding |
| `BbPaginationLink` page button or anchor with active styling | None | `PaginationLink`: renders `<a data-slot="pagination-link">` when `Href` is set else `<button type="button" data-slot="pagination-link">`, with `Prop<bool> IsActive = false` (`aria-current="page"`, `data-active="true"`, `data-state="active|inactive"`), `Prop<string> Size = "icon"` (`icon`, `default`, `sm`, `lg`), `Prop<string?> Href`, `Prop<bool> Disabled = false`, `Action? OnClick`, `Slot? ChildContent`, and `PaginationLink.Classes(isActive, size)`. | TUnit link/button polymorphism, active/disabled states, sizes, reactive updates |
| `BbPaginationPrevious` & `BbPaginationNext` navigation controls | None | `PaginationPrevious` & `PaginationNext`: built on `PaginationLink` (`Size="default"`) with inline RTL-aware chevron `<svg class="size-4 rtl:rotate-180">`, `Prop<string> Label` (`"Previous"` / `"Next"`), `Prop<string?> Href`, `Prop<bool> Disabled = false`, and `Action? OnClick`. | TUnit labels, RTL chevron mirroring, disabled behavior, click callbacks |
| `BbPaginationEllipsis` truncated range indicator | None | `PaginationEllipsis`: `<span aria-hidden="true" data-slot="pagination-ellipsis">` with inline 3-dot `<svg>` (or optional `ChildContent`) and `<span class="sr-only">` driven by `Prop<string> Label = "More pages"`. | TUnit default SVG, `sr-only` label, reactive `Label` |

### Deliberate Kit-convention adaptations from Blueprint

- **Composable-first architecture**: Provides the 7 core composable primitives matching Kit v0.2.0 and shadcn/ui composition without coupling to a Blazor `PaginationState` class or requiring extra NuGet packages.
- **Self-contained Kit button classes**: `PaginationLink.Classes(isActive, size)` embeds the Kit outline (active) and ghost (inactive) button utilities directly so `@blueprint/pagination` installs with `registryDependencies: []`.
- **Zero extra icon dependency**: Inline chevron and ellipsis `<svg>` elements apply `rtl:rotate-180` on directional chevrons and eliminate any icon package dependency.
- **Logical CSS utilities only**: Previous and next controls use `sm:ps-2.5` and `sm:pe-2.5` instead of physical horizontal padding.

## Registry and lifecycle

- **Registry entry**: `src/Components/Pagination/component.json` (`name: "pagination"`, `title: "Pagination"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Pagination` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Pagination.nwui`, `PaginationContent.nwui`, `PaginationItem.nwui`, `PaginationLink.cs`, `PaginationPrevious.nwui`, `PaginationNext.nwui`, `PaginationEllipsis.nwui`.
- **State ownership & disposal**: Stateless semantic controls driven by reactive `Prop<T>` bindings and callbacks; NetWasm.UI disposes all subscriptions on unmount. Zero custom JS, zero unmanaged handles.
- **Accessibility & presentation**: Semantic `<nav role="navigation" aria-label="pagination">` landmark, `aria-current="page"` on active page links, `aria-label` on previous/next controls, `aria-disabled="true"` + `tabindex="-1"` on disabled anchors and native `disabled` on disabled buttons, `sr-only` text on ellipsis, and `rtl:rotate-180` directional chevrons.

## Verification

Pending batch verification run:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Pending |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Pending |
| Unit & manifest tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | Pending |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | Pending |
