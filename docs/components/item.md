# Item

## Evidence

- **Scope**: `Item`, `ItemGroup`, `ItemHeader`, `ItemMedia`, `ItemContent`, `ItemTitle`, `ItemDescription`, `ItemActions`, `ItemFooter`, `ItemSeparator` (installed as `@blueprint/item`).
- **Status**: Implemented; pending batch solution build, unit tests, CLI consumer install verification, and Playwright browser checks.
- **Kit coverage**: Checked `dotnet nwui list` on `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `item` list-item family exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry family.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Item) (`BbItem.razor`, `BbItem.razor.cs`, `BbItemGroup.razor*`, `BbItemHeader.razor*`, `BbItemMedia.razor*`, `BbItemContent.razor*`, `BbItemTitle.razor*`, `BbItemDescription.razor*`, `BbItemActions.razor*`, `BbItemFooter.razor*`, `BbItemSeparator.razor*`, `ItemVariant.cs`, `ItemSize.cs`, `ItemMediaVariant.cs`).
  - Live v4 API reference: [`item.txt`](https://blazorblueprintui.com/llms/components/item.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Batch build/tests/browser checks pending coordinator execution; manual screen reader and physical-device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbItem` root container, `Variant` (`Default`/`Outline`/`Muted`), `Size` (`Default`/`Sm`), `AsChild` (`"a"`/`"button"`/`null`), `Href`, interactive hover styles | None | `Item` (`Item.cs`) in `NetWasmBlueprint`: `Prop<string> Variant = "default"` (`"default"`, `"outline"`, `"muted"`), `Prop<string> Size = "default"` (`"default"`, `"sm"`), `string? AsChild` (`"a"`, `"button"`, or `null` for `<div>`), `Prop<string?> Href`, `Prop<bool> Interactive = false`, `Slot? ChildContent`, `Attributes` splatted onto the rendered native element with `data-slot="item"`, `data-variant`, `data-size`, `data-interactive`. Static `NormalizeVariant`, `NormalizeSize`, `NormalizeAsChild`, and `Classes` exposed. | TUnit variant, size, polymorphic `a`/`button`/`div`, reactive updates, and attribute forwarding tests |
| `BbItemGroup` list container (`role="list"`, vertical flex layout) | None | `ItemGroup` (`ItemGroup.nwui`): `<div data-slot="item-group" role="list">` with `ItemGroup.InGroup` context so descendant non-interactive `<div>` `Item`s automatically receive `role="listitem"`. | TUnit group context and semantics tests |
| `BbItemHeader` & `BbItemFooter` full-width space-between sections | None | `ItemHeader` (`ItemHeader.nwui`) and `ItemFooter` (`ItemFooter.nwui`): `<div data-slot="item-header">` / `<div data-slot="item-footer">` with `flex basis-full items-center justify-between gap-2`. | TUnit sub-component slot and class tests |
| `BbItemMedia` (`Variant`: `Default`/`Icon`/`Image`) | None | `ItemMedia` (`ItemMedia.nwui`): `Prop<string> Variant = "default"` (`"default"`, `"icon"` `size-8 rounded-md border`, `"image"` `size-10 overflow-hidden rounded-lg`), `data-slot="item-media"`, `data-variant`. | TUnit media variant and reactive tests |
| `BbItemContent`, `BbItemTitle`, `BbItemDescription`, `BbItemActions` | None | `ItemContent`, `ItemTitle`, `ItemDescription`, `ItemActions` (`.nwui` files): `<div data-slot="item-content">` (`min-w-0 flex-1 flex-col gap-1`), `<div data-slot="item-title">` (`font-medium leading-none`), `<div data-slot="item-description">` (`line-clamp-2 text-sm text-muted-foreground`), `<div data-slot="item-actions">` (`ms-auto flex shrink-0 items-center gap-2`). | TUnit composition and logical class tests |
| `BbItemSeparator` horizontal divider between items | Kit `Separator` exists, kept self-contained | `ItemSeparator` (`ItemSeparator.nwui`): self-contained `<div role="separator" aria-orientation="horizontal" data-slot="item-separator" class="my-1 h-px w-full shrink-0 bg-border">` so `item` has `registryDependencies: []`. | TUnit separator semantics and attributes tests |

### Deliberate Kit-convention adaptations from Blueprint

- **String variants instead of enums**: Matches Kit v0.2.0 (`Variant = "default" | "outline" | "muted"`, `Size = "default" | "sm"`, `ItemMedia` `Variant = "default" | "icon" | "image"` with fallback to `"default"`).
- **Explicit `Interactive` prop for clickable `<div>` items**: NetWasm.UI `Attributes` is `Content[]` rather than an inspectable dictionary, so `AsChild="a"` and `AsChild="button"` are automatically interactive while clickable `<div>` items can opt into hover/focus styles with `Interactive="@(true)"`.
- **Self-contained `ItemSeparator`**: Uses a semantic `<div role="separator" aria-orientation="horizontal" data-slot="item-separator">` directly instead of depending on `@nwui/separator`, keeping `registryDependencies` empty.
- **Logical alignment & `flex-wrap`**: Uses `text-start` on `Item` (aligning `<button>` text to inline-start in both LTR and RTL), `flex-wrap` so full-width `ItemHeader`/`ItemFooter` wrap onto their own lines, and `ms-auto` on `ItemActions` so trailing controls align cleanly in LTR and RTL.

## Registry and lifecycle

- **Registry entry**: `src/Components/Item/component.json` (`name: "item"`, `title: "Item"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Item` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Item.cs`, `ItemActions.nwui`, `ItemContent.nwui`, `ItemDescription.nwui`, `ItemFooter.nwui`, `ItemGroup.nwui`, `ItemHeader.nwui`, `ItemMedia.nwui`, `ItemSeparator.nwui`, `ItemTitle.nwui`.
- **State ownership & disposal**: `ItemGroup` provides a scoped `ItemGroup.InGroup` context; all parts are stateless reactive components driven by `Prop<T>` and `Slot?`. NetWasm.UI disposes scopes and event listeners automatically on unmount. No custom JS, timers, or unmanaged handles.
- **Accessibility & presentation**: Native `<a>`, `<button type="button">`, `role="list"`, `role="listitem"` (for non-interactive `<div>` items in a group), and `role="separator"`; keyboard `focus-visible:ring-2 focus-visible:ring-ring`; logical CSS utilities (`text-start`, `ms-auto`); Kit semantic color tokens (`border-border`, `bg-background`, `bg-muted`, `hover:bg-accent`, `text-foreground`, `text-muted-foreground`).

## Verification

Pending batch verification by coordinator (solution build, `dotnet nwui registry build`, TUnit + CLI consumer tests, and Playwright browser checks across Chromium, Firefox, and WebKit).

### Skipped / pending checks

- **Solution build, unit tests, CLI consumer install, and Playwright browser tests**: Deferred to batch verification run.
- **Manual screen reader & physical mobile device checks**: Pending.
