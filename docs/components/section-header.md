# SectionHeader

## Evidence

- **Scope**: `SectionHeader` (installed as `@blueprint/sectionheader`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` bundled catalog and `NwUi.Primitives`. No `sectionheader` family or equivalent heading-with-actions layout component exists in NetWasm.UI.Kit. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/SectionHeader) (`BbSectionHeader.razor`).
  - Live v4 API reference: [`section-header.txt`](https://blazorblueprintui.com/llms/components/section-header.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Build, TUnit, registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbSectionHeader` root row (`flex items-center justify-between gap-4`, `Class`, `AdditionalAttributes`) | None | `SectionHeader` in `NetWasmBlueprint`: `<div data-slot="section-header" data-size="..." data-separator="...">` with responsive `flex-col sm:flex-row sm:items-center sm:justify-between` layout and `Attributes` splatted onto the root `<div>`. Static `SectionHeader.Classes(size, separator)` exposed per Kit convention. | TUnit defaults/variants/attributes |
| `Title` (`string?`) and `HeadingLevel` (`1..6`, default `2`) rendered as `<h1..h6>` even when `Title` is empty | None | `@prop string? Title;` and `@prop int HeadingLevel = 2;`. Renders `<h1..h6 data-slot="section-header-title">` via reactive `@switch`. Out-of-range heading levels normalize safely to `2` via `NormalizeHeadingLevel`. Static `TitleClasses(size)` exposed. | TUnit heading levels, normalization, reactive title updates |
| `Description` (`string?`) rendered in `<p>` only when non-empty | None | `@prop string? Description;`. Renders `<p data-slot="section-header-description">` only when `!string.IsNullOrWhiteSpace(Description.Value)`. Static `DescriptionClasses(size)` exposed. | TUnit description presence, whitespace omission, reactive toggle |
| `Actions` (`RenderFragment?`) in non-shrinking trailing container | None | `Slot? Actions` rendered in `<div data-slot="section-header-actions" class="flex shrink-0 flex-wrap items-center gap-2">` only when set. | TUnit actions slot rendering & preservation across updates |
| `Separator` (`bool`, default `false`) decorative bottom CSS border + bottom padding | None | `@prop bool Separator = false;`. Sets `data-separator="true"` and adds `border-b border-border` with size-matched bottom padding (`pb-2.5` / `pb-3` / `pb-4`). Decorative border with no ARIA role, matching Blueprint. | TUnit separator toggle and classes |
| Kit scale & eyebrow ergonomics | None | Added `@prop string Size = "default"` (`"sm"`, `"default"`, `"lg"`, unknown falls back to `"default"`) and optional `Slot? Eyebrow` rendered above the heading in `<div data-slot="section-header-eyebrow">`. | TUnit size variants and eyebrow slot |

### Deliberate Kit-convention adaptations from Blueprint

- **Attributes instead of separate `Class` parameter**: Matches Kit v0.2.0 (`@attributes="Attributes"`), where callers pass `class="..."` and HTML attributes together.
- **Fallback normalization for `HeadingLevel`**: Blueprint throws `ArgumentOutOfRangeException` when `HeadingLevel` is outside `1..6`; `SectionHeader` normalizes out-of-range values to `2` to match Kit's reactive fallback-to-default convention without throwing during signal updates.
- **Responsive stacking**: Uses `flex-col sm:flex-row sm:items-center sm:justify-between` so long headings and trailing action buttons stack cleanly on narrow mobile viewports while preserving Blueprint's horizontal row on `sm` and wider viewports.
- **Optional `Size` and `Eyebrow`**: Adds `"sm" | "default" | "lg"` typography scale variants (defaulting to Blueprint's `text-lg` title and `text-sm` description) and an optional `Eyebrow` slot for badges or category labels without affecting default markup.

## Registry and lifecycle

- **Registry entry**: `src/Components/SectionHeader/component.json` (`name: "sectionheader"`, `title: "SectionHeader"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/SectionHeader` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `SectionHeader.nwui`.
- **State ownership & disposal**: Stateless template component driven purely by reactive `Prop<T>` inputs (`Title`, `Description`, `HeadingLevel`, `Size`, `Separator`) and `Slot?` projections (`Eyebrow`, `Actions`). No unmanaged handles, timers, or JavaScript interop.
- **Accessibility & presentation**: Semantic `<h1..h6>` heading element and `<p>` description, decorative separator border (no ARIA role), native action controls preserved as passed, RTL-automatic flexbox layout with zero physical left/right utilities, and semantic Tailwind theme tokens (`text-foreground`, `text-muted-foreground`, `border-border`).

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification across Batch 1.
