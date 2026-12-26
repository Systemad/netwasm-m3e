# Timeline

## Evidence

- **Scope**: `Timeline`, `TimelineItem`, `TimelineConnector`, `TimelineIcon`, `TimelineContent`, `TimelineHeader`, `TimelineTitle`, `TimelineTime`, `TimelineDescription` (installed as `@blueprint/timeline`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` bundled catalog and `NwUi.Primitives`. No chronological timeline component exists in NetWasm.UI.Kit. Decision: new standalone native NetWasmBlueprint registry component.
- **Blueprint source**: Inspired by Blazor Blueprint `BbTimeline` (`https://blazorblueprintui.com/llms/components/timeline.txt`), adapted to composable semantic HTML parts with pure logical Tailwind v4 positioning and zero custom JavaScript.
- **Licenses**: MIT-licensed clean-room native NetWasm.UI implementation with zero custom JavaScript.
- **Missing evidence**: Build, TUnit, registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `Timeline` root `<ol>` with variant and scale context | None | `Timeline`: `<ol data-slot="timeline" data-variant="..." data-size="...">`. Props: `Prop<string> Variant = "default"` (`"default" \| "compact" \| "bordered"`), `Prop<string> Size = "default"` (`"sm" \| "default" \| "lg"`), `Slot? ChildContent`, `Attributes`. Provides reactive `LayoutContext` to descendants. | TUnit defaults, variants, sizes, reactive context |
| `TimelineItem` entry `<li>` along logical inline-start rail | None | `TimelineItem`: `<li data-slot="timeline-item" data-state="...">`. Props: `Prop<string> Status = "default"` (`"default" \| "completed" \| "active" \| "pending" \| "error"`), `Slot? ChildContent`, `Attributes`. Uses logical `ps-*` indentation so RTL mirrors cleanly. | TUnit semantic `<li>`, status, spacing |
| `TimelineConnector` vertical rail line | None | `TimelineConnector`: `<div data-slot="timeline-connector" aria-hidden="true" data-style="..." data-color="...">`. Props: `Prop<string> Style = "solid"` (`"solid" \| "dashed" \| "dotted"`), `Prop<string> Color = "default"` (`"default" \| "primary" \| "secondary" \| "destructive" \| "muted"`), `Attributes`. Uses logical `start-*` and `border-s-2` and hides automatically on the final item via `group-last:hidden`. | TUnit `aria-hidden`, styles, colors, reactive size |
| `TimelineIcon` circular icon marker | None | `TimelineIcon`: `<div data-slot="timeline-icon" data-color="..." data-variant="..." data-size="...">`. Props: `Prop<string> Color = "default"` (`"default" \| "primary" \| "secondary" \| "destructive" \| "muted"`), `Prop<string> Variant = "solid"` (`"solid" \| "outline"`), `Prop<string?> Size`, `Slot? ChildContent` (defaults to centered dot), `Attributes`. Positioned at `start-0`. | TUnit colors, solid/outline variants, custom icon, fallback dot |
| `TimelineContent` entry content column | None | `TimelineContent`: `<div data-slot="timeline-content">` with `Slot? ChildContent`, `Attributes`, constant `Classes`. | TUnit slot, classes, forwarding |
| `TimelineHeader` title and time row | None | `TimelineHeader`: `<div data-slot="timeline-header">` with `Slot? ChildContent`, `Attributes`, constant `Classes`. | TUnit slot, classes, forwarding |
| `TimelineTitle` semantic `<h3>` heading | None | `TimelineTitle`: `<h3 data-slot="timeline-title">` with `Slot? ChildContent`, `Attributes`, constant `Classes`. | TUnit tag, classes, forwarding |
| `TimelineTime` semantic `<time>` element | None | `TimelineTime`: `<time data-slot="timeline-time" datetime="...">` with `Prop<string?> DateTime`, `Slot? ChildContent`, `Attributes`, constant `Classes`. | TUnit `<time>`, `datetime`, forwarding |
| `TimelineDescription` semantic `<p>` body | None | `TimelineDescription`: `<p data-slot="timeline-description">` with `Slot? ChildContent`, `Attributes`, constant `Classes`. | TUnit `<p>`, classes, forwarding |

## Registry and lifecycle

- **Registry entry**: `src/Components/Timeline/component.json` (`name: "timeline"`, `title: "Timeline"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Timeline` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Timeline.nwui`, `TimelineItem.nwui`, `TimelineConnector.nwui`, `TimelineIcon.nwui`, `TimelineContent.nwui`, `TimelineHeader.nwui`, `TimelineTitle.nwui`, `TimelineTime.nwui`, `TimelineDescription.nwui`.
- **State ownership & disposal**: `Timeline` provides a scoped `LayoutContext` wrapping reactive `Variant` and `Size` getters. Descendant `TimelineItem`, `TimelineConnector`, and `TimelineIcon` read those getters reactively without manual subscriptions or disposal hooks, and work standalone with default values when rendered outside a `Timeline`.
- **Accessibility & presentation**: Semantic `<ol>` / `<li>` / `<h3>` / `<time>` / `<p>` landmarks, `aria-hidden="true"` on decorative `TimelineConnector` lines and fallback dots, and 100% logical CSS (`ps-9`/`ps-12`/`ps-14`, `start-0`, `start-[11px]`/`start-[15px]`/`start-[19px]`, `border-s-2`, `text-start`) so LTR and RTL render symmetrically.

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification.
