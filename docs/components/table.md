# Table

## Evidence

- **Scope**: `Table`, `TableHeader`, `TableBody`, `TableFooter`, `TableRow`, `TableHead`, `TableCell`, `TableCaption` (installed as `@blueprint/table`).
- **Status**: Implemented; awaiting batch build, unit, CLI consumer, and browser verification.
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `table` entry exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Primitives/Primitives/Table) (`BbTable.razor`, `BbTableHeader.razor`, `BbTableHeaderCell.razor`, `BbTableBody.razor`, `BbTableRow.razor`, `BbTableCell.razor`, `BbTablePagination.razor`).
  - Live v4 API reference: [`table.txt`](https://blazorblueprintui.com/llms/primitives/table.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Batch build, unit tests, CLI install tests, Playwright browser checks, axe-core scans, manual screen reader verification, and physical mobile device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbTable<TData>` root `<table>` element (`Class`, `AdditionalAttributes`, `AriaLabel`) | None | `Table` in `NetWasmBlueprint`: renders scrollable `<div data-slot="table-container">` wrapping `<table data-slot="table">`. Exposes `Prop<string?> ContainerClass`, `Slot? ChildContent`, `Table.ContainerClasses`, `Table.ContainerClassesFor(containerClass)`, `Table.Classes`. Forwards `Attributes` to `<table>`. | TUnit semantic structure, container class & attribute forwarding |
| `BbTableHeader` (`<thead>`) | None | `TableHeader`: `<thead data-slot="table-header">` with `TableHeader.Classes`, `Slot? ChildContent`, `Attributes` forwarded to `<thead>`. | TUnit markup & attribute forwarding |
| `BbTableBody` (`<tbody>`) | None | `TableBody`: `<tbody data-slot="table-body">` with `TableBody.Classes`, `Slot? ChildContent`, `Attributes` forwarded to `<tbody>`. | TUnit markup & attribute forwarding |
| Footer summary section (shadcn/HTML semantic `<tfoot>`) | None | `TableFooter`: `<tfoot data-slot="table-footer">` with `TableFooter.Classes` (`border-t bg-muted/50 font-medium [&>tr]:last:border-b-0`), `Slot? ChildContent`, `Attributes` forwarded to `<tfoot>`. | TUnit markup & attribute forwarding |
| `BbTableRow<TData>` (`<tr>` with selection state) | None | `TableRow`: `<tr data-slot="table-row">` with `Prop<bool> Selected = false` emitting `data-state="selected"` when true, `TableRow.Classes` (`hover:bg-muted/50 data-[state=selected]:bg-muted`), `Slot? ChildContent`, `Attributes` forwarded to `<tr>`. | TUnit reactive `Selected` toggling, `data-state` forwarding & lifecycle |
| `BbTableHeaderCell<TData>` (`<th>`) | None | `TableHead`: `<th data-slot="table-head" scope="col">` with logical `text-start` and `[&:has([role=checkbox])]:pe-0`, `TableHead.Classes`, `Slot? ChildContent`, `Attributes` forwarded to `<th>` (allowing `scope` override). | TUnit logical alignment, `scope`, & attribute forwarding |
| `BbTableCell` (`<td>`) | None | `TableCell`: `<td data-slot="table-cell">` with logical `[&:has([role=checkbox])]:pe-0`, `TableCell.Classes`, `Slot? ChildContent`, `Attributes` forwarded to `<td>`. | TUnit markup, logical padding & attribute forwarding |
| Table caption (HTML semantic `<caption>`) | None | `TableCaption`: `<caption data-slot="table-caption">` with `TableCaption.Classes` (`mt-4 text-sm text-muted-foreground`), `Slot? ChildContent`, `Attributes` forwarded to `<caption>`. | TUnit markup & attribute forwarding |

### Deliberate Kit-convention adaptations from Blueprint

- **Clean semantic table composition instead of generic headless data primitive**: Blazor Blueprint's `BbTable<TData>` lives in `BlazorBlueprint.Primitives` and bundles generic sorting, pagination, and JS row-key handling for `BbDataTable`/`BbDataGrid`. In NetWasmBlueprint, `@blueprint/table` provides the clean, styled, zero-JS shadcn/Kit semantic table family (`Table`, `TableHeader`, `TableBody`, `TableFooter`, `TableRow`, `TableHead`, `TableCell`, `TableCaption`) that composes naturally with `@foreach`, reactive `Signal<T>`, and Kit form controls. Higher-level sorting/pagination/data-grid workflows belong in future `DataTable`/`DataGrid` components.
- **Logical CSS properties**: Uses `text-start` and `[&:has([role=checkbox])]:pe-0` in place of physical `text-left` / `pr-0` so LTR and RTL mirror automatically.
- **Attributes instead of separate `Class` parameter**: Matches Kit v0.2.0 (`@attributes="Attributes"`), where callers pass `class`, `aria-label`, `colspan`, `scope`, and event handlers directly to each semantic element.

## Registry and lifecycle

- **Registry entry**: `src/Components/Table/component.json` (`name: "table"`, `title: "Table"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Table` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Table.nwui`, `TableHeader.nwui`, `TableBody.nwui`, `TableFooter.nwui`, `TableRow.nwui`, `TableHead.nwui`, `TableCell.nwui`, `TableCaption.nwui`.
- **State ownership & disposal**: Stateless semantic wrappers; `TableRow.Selected` and `Table.ContainerClass` are fine-grained reactive `Prop<T>` bindings tracked and disposed automatically by NetWasm.UI. Zero custom JS, zero unmanaged handles.
- **Accessibility & presentation**: Native HTML table elements (`<table>`, `<thead>`, `<tbody>`, `<tfoot>`, `<tr>`, `<th scope="col">`, `<td>`, `<caption>`), responsive `overflow-x-auto` container, logical `text-start`/`pe-0` for RTL, semantic Tailwind tokens (`bg-muted/50`, `bg-muted`, `text-foreground`, `text-muted-foreground`, `border-b`, `border-t`) for light/dark themes.

## Verification

Pending batch verification run across all Batch 1 components:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Pending |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Pending |
| Unit & manifest tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | Pending |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | Pending |
