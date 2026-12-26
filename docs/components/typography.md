# Typography

## Evidence

- **Scope**: `TypographyH1`, `TypographyH2`, `TypographyH3`, `TypographyH4`, `TypographyP`, `TypographyBlockquote`, `TypographyInlineCode`, `TypographyLead`, `TypographyLarge`, `TypographySmall`, `TypographyMuted` (installed as `@blueprint/typography`).
- **Status**: Candidate revision (implemented locally; coordinator build, test, and browser verification pending).
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` bundled catalog and `NwUi.Primitives`. No semantic typography component family exists in NetWasm.UI.Kit. Decision: new standalone native NetWasmBlueprint registry component.
- **Blueprint source**: Ported from Blazor Blueprint `BbTypography` (`https://blazorblueprintui.com/llms/components/typography.txt`), replacing physical `border-l-2 pl-6` on `TypographyBlockquote` with logical `border-s-2 border-border ps-6` for RTL support.
- **Licenses**: MIT-licensed clean-room native NetWasm.UI implementation with zero custom JavaScript.
- **Missing evidence**: Build, TUnit, registry install, Playwright browser checks, axe-core scan, manual screen reader verification, and physical mobile device checks are pending coordinator verification.

## Contract

| Part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `TypographyH1` (`<h1>`) | None | `data-slot="typography-h1"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographyH2` (`<h2>`) | None | `data-slot="typography-h2"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographyH3` (`<h3>`) | None | `data-slot="typography-h3"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographyH4` (`<h4>`) | None | `data-slot="typography-h4"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographyP` (`<p>`) | None | `data-slot="typography-p"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographyBlockquote` (`<blockquote>`) | None | `data-slot="typography-blockquote"`, logical `mt-6 border-s-2 border-border ps-6 italic`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, logical classes, forwarding |
| `TypographyInlineCode` (`<code>`) | None | `data-slot="typography-inline-code"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographyLead` (`<p>`) | None | `data-slot="typography-lead"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographyLarge` (`<div>`) | None | `data-slot="typography-large"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographySmall` (`<small>`) | None | `data-slot="typography-small"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |
| `TypographyMuted` (`<p>`) | None | `data-slot="typography-muted"`, `Classes`, `Slot? ChildContent`, `Attributes` | TUnit tag, slot, classes, forwarding |

## Registry and lifecycle

- **Registry entry**: `src/Components/Typography/component.json` (`name: "typography"`, `title: "Typography"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Typography` under consumer namespace `<Consumer>.Components.UI.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `TypographyH1.nwui`, `TypographyH2.nwui`, `TypographyH3.nwui`, `TypographyH4.nwui`, `TypographyP.nwui`, `TypographyBlockquote.nwui`, `TypographyInlineCode.nwui`, `TypographyLead.nwui`, `TypographyLarge.nwui`, `TypographySmall.nwui`, `TypographyMuted.nwui`.
- **State ownership & disposal**: Stateless semantic wrappers with zero signals, timers, or JavaScript interop.
- **Accessibility & presentation**: Preserves native HTML heading, paragraph, blockquote, inline code, and small element semantics, uses theme tokens (`border-border`, `bg-muted`, `text-muted-foreground`), and uses logical `border-s-2 ps-6` on `TypographyBlockquote` for automatic RTL mirroring.

## Verification

Pending coordinator build, TUnit, registry install, and Playwright browser verification.
