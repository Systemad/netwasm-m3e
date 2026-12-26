# Empty

## Evidence

- **Scope**: `Empty` (installed as `@blueprint/empty`).
- **Status**: Implemented; pending batch solution build, unit tests, CLI consumer install verification, and Playwright browser checks.
- **Kit coverage**: Checked `dotnet nwui list` on `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `empty` entry or equivalent exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Empty) (`BbEmpty.razor`, `EmptySize.cs`).
  - Live v4 API reference: [`empty.txt`](https://blazorblueprintui.com/llms/components/empty.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Batch build/tests/browser checks pending coordinator execution; manual screen reader and physical-device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbEmpty` container, `Size` (`EmptySize.Small` / `Default` / `Large`), `Class`, `AdditionalAttributes` | None | `Empty` in `NetWasmBlueprint`: `Prop<string> Size = "default"` (`"sm"` `py-6`, `"default"` `py-12`, `"lg"` `py-20`; unknown falls back to `"default"`), `Attributes` splatted onto `<div data-slot="empty" data-size="...">`. Static `NormalizeSize`, `Classes`, `IconClasses`, `TitleClasses`, and `DescriptionClasses` exposed. | TUnit defaults, size variants, and attribute forwarding tests |
| `BbEmpty` `Title` and `Description` | None | `Prop<string?> Title` renders `<h3 data-slot="empty-title">` when non-whitespace (`text-sm` / `text-lg` / `text-xl`); `Prop<string?> Description` renders `<p data-slot="empty-description">` when non-whitespace (`text-sm text-muted-foreground max-w-sm`). Both update reactively without remounting the container. | TUnit reactive title/description presence and sizing tests |
| `BbEmpty` `Icon` and `ChildContent` slots + dedicated `Action` slot | None | `Slot? Icon` (`[data-slot=empty-icon]`, `size-8` / `size-12` / `size-16`, `[&>svg]:size-full`), `Slot? ChildContent` (`[data-slot=empty-content]`), and `Slot? Action` (`[data-slot=empty-action]`). Each wrapper mounts only when its slot is provided. | TUnit slot rendering and lifecycle tests |

### Deliberate Kit-convention adaptations from Blueprint

- **String variants instead of `EmptySize` enum**: Matches Kit v0.2.0 (`Size = "sm" | "default" | "lg"` with fallback to `"default"`).
- **Dedicated `Action` slot alongside `ChildContent`**: Keeps Blueprint's `ChildContent` compatibility while also allowing consumers to separate supplementary content from action buttons via `<template slot="Action">`.
- **Attributes instead of separate `Class` parameter**: Matches Kit v0.2.0 attribute splatting onto the root `<div>`.
- **Logical padding & symmetric alignment**: Uses `px-6`, `py-*`, and centered flex column layout so LTR and RTL render identically with zero physical directional classes.

## Registry and lifecycle

- **Registry entry**: `src/Components/Empty/component.json` (`name: "empty"`, `title: "Empty"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Empty` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Empty.nwui`.
- **State ownership & disposal**: Stateless reactive component driven by caller `Prop<T>` and `Slot?` properties; NetWasm.UI disposes reactive branches automatically on unmount. No custom JS, timers, or unmanaged handles.
- **Accessibility & presentation**: Semantic `<h3>` heading and `<p>` description, caller-forwarded ARIA attributes (e.g., `role="status"`, `aria-live="polite"`), logical centered layout for LTR/RTL, and Kit semantic color tokens (`text-foreground`, `text-muted-foreground`).

## Verification

Pending batch verification by coordinator (solution build, `dotnet nwui registry build`, TUnit + CLI consumer tests, and Playwright browser checks across Chromium, Firefox, and WebKit).

### Skipped / pending checks

- **Solution build, unit tests, CLI consumer install, and Playwright browser tests**: Deferred to batch verification run.
- **Manual screen reader & physical mobile device checks**: Pending.
