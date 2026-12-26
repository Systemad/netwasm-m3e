# Image

## Evidence

- **Scope**: `Image` (installed as `@blueprint/image`).
- **Status**: Implemented; pending batch solution build, unit tests, CLI consumer install verification, and Playwright browser checks.
- **Kit coverage**: Checked `dotnet nwui list` on `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `image` component exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Image) (`BbImage.razor`, `BbImage.razor.cs`, `ImageFit.cs`).
  - Live v4 API reference: [`image.txt`](https://blazorblueprintui.com/llms/components/image.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with an inline default `image-off` SVG and zero external dependencies or custom JavaScript.
- **Missing evidence**: Batch build/tests/browser checks pending coordinator execution; manual screen reader and physical-device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbImage` `Src`, `Alt`, `FallbackSrc`, `Fallback`, `Lazy`, `OnLoad`, `OnError` | None | `Image` (`Image.nwui`) in `NetWasmBlueprint`: `Prop<string?> Source`, `Prop<string?> Alt`, `Prop<string?> FallbackSource`, `Prop<bool> Lazy = true`, `Slot? Placeholder`, `Slot? Fallback`, `Action? OnLoad`, `Action? OnError`. Exposes `data-slot="image"`, `data-state="loading"\|"loaded"\|"error"\|"empty"`, `data-fallback="true"` (when using `FallbackSource`), and `decoding="async"`. | TUnit load/error/empty/fallback/source-change lifecycle tests |
| `BbImage` `Fit` (`ImageFit` enum) plus container framing (`AspectRatio`, `Radius`) | None | `Prop<string> Fit = "cover"` (`"cover"`, `"contain"`, `"fill"`, `"none"`, `"scale-down"`), `Prop<string> AspectRatio = "auto"` (`"auto"`, `"square"`, `"video"`, `"4/3"`, `"3/2"`, `"21/9"`), `Prop<string> Radius = "none"` (`"none"`, `"sm"`, `"md"`, `"lg"`, `"xl"`, `"full"`). Unknown values fall back to defaults. Static `NormalizeFit`, `NormalizeAspectRatio`, `NormalizeRadius`, `Classes`, and `ImageClasses` exposed. | TUnit variant normalization and class tests |
| `BbImage` accessible fallback and default `image-off` placeholder | None | `[data-slot=image-fallback]` preserves `role="img"` and `aria-label="@Alt"` when `Alt` is non-empty, or `aria-hidden="true"` when `Alt` is empty (decorative). Renders custom `Fallback` slot when provided, otherwise an inline SVG `image-off` icon (`dependencies.nuget: ["NwUi"]`). | TUnit accessible fallback and decorative image tests |
| `BbImage` reactive `Src` reset | None | Scoped `Effect` in `OnInit()` resets `loadedSource`, `failedSource`, `loadedFallbackSource`, and `failedFallbackSource` whenever `Source` changes (and resets fallback tracking when `FallbackSource` changes) without remounting the container. | TUnit source-change reset and 20 lifecycle cycles tests |

### Deliberate Kit-convention adaptations from Blueprint

- **Property names aligned with `AvatarImage` and Kit string variants**: Uses `Source` and `FallbackSource` (matching `AvatarImage.Source`), and string variants for `Fit`, `AspectRatio`, and `Radius` instead of C# enums.
- **Unified `<div data-slot="image">` frame**: Wraps `<img>`, optional `Placeholder` overlay, and `[data-slot=image-fallback]` in a single clipped frame so caller `class` / `Attributes`, `AspectRatio`, and `Radius` apply consistently across loading, loaded, error, and empty states without remounting the root container.
- **Added `AspectRatio`, `Radius`, and `Placeholder` slot**: Extends Blueprint's `BbImage` with declarative aspect ratio frames (`auto`, `square`, `video`, `4/3`, `3/2`, `21/9`), radius tokens (`none`..`full`), and a `Placeholder` slot shown while loading. `Fit` defaults to `"cover"` so framed aspect-ratio images fill their box cleanly by default.
- **Zero-dependency default icon & graceful double-failure**: Uses an inline SVG `image-off` icon (no icon package dependency) and gracefully transitions to `[data-slot=image-fallback]` with `data-state="error"` if `FallbackSource` also fails (never retrying or looping).

## Registry and lifecycle

- **Registry entry**: `src/Components/Image/component.json` (`name: "image"`, `title: "Image"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Image` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Image.nwui`.
- **State ownership & disposal**: Local `Signal<string?>` state (`loadedSource`, `failedSource`, `loadedFallbackSource`, `failedFallbackSource`) and a scoped `Effect` registered in `OnInit()` that NetWasm.UI disposes automatically with the component scope. No custom JS, timers, or unmanaged handles.
- **Accessibility & presentation**: Native `<img>` with `alt` and `decoding="async"`, `role="img"` + `aria-label` on non-decorative fallbacks, `aria-hidden="true"` on decorative fallbacks and loading placeholders, symmetric logical layout for LTR/RTL, and Kit semantic tokens (`bg-muted`, `text-muted-foreground`).

## Verification

Pending batch verification by coordinator (solution build, `dotnet nwui registry build`, TUnit + CLI consumer tests, and Playwright browser checks across Chromium, Firefox, and WebKit).

### Skipped / pending checks

- **Solution build, unit tests, CLI consumer install, and Playwright browser tests**: Deferred to batch verification run.
- **Manual screen reader & physical mobile device checks**: Pending.
