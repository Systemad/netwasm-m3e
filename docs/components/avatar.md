# Avatar

## Evidence

- **Scope**: `Avatar`, `AvatarImage`, `AvatarFallback`, `AvatarGroup` (installed as `@blueprint/avatar`).
- **Status**: Implemented and verified locally (candidate revision; manual screen reader and physical-device checks remain pending).
- **Kit coverage**: Checked `dotnet nwui list` on `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). No `avatar` entry or equivalent exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Pinned commit: [`8e6d647c9b3a3d0edf10a453e9b81a503ef70253`](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Avatar) (`AvatarSize.cs`, `BbAvatar.razor`, `BbAvatar.razor.cs`, `BbAvatarImage.razor`, `BbAvatarImage.razor.cs`, `BbAvatarFallback.razor`, `BbAvatarFallback.razor.cs`, `BbAvatarGroup.razor`).
  - Live v4 API reference: [`avatar.txt`](https://blazorblueprintui.com/llms/components/avatar.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with no copied assets or custom JavaScript.
- **Missing evidence**: Manual screen reader verification and physical mobile device checks remain pending until run.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbAvatar` root circular container, `Size` (`Small`/`Default`/`Large`/`ExtraLarge`), `Class`, `AdditionalAttributes` | None | `Avatar` in `NetWasmBlueprint`: `Prop<string> Size = "default"` (`"sm"` 32px, `"default"` 40px, `"lg"` 48px, `"xl"` 64px; unknown falls back to `"default"`), `Slot? ChildContent`, `Attributes` splatted onto `<span data-slot="avatar" data-size="...">`. Static `Avatar.Classes(size, inGroup)` exposed per Kit convention. | TUnit defaults/variants/attributes + Playwright sizing |
| `BbAvatar` status dot (`ShowDot`, `DotClass` defaulting to `bg-primary`, sized per avatar size, `bottom-0 end-0` with `ring-2 ring-background`) | None | `Prop<bool> ShowDot = false`, `Prop<string?> DotClass = null`. Renders `<span data-slot="avatar-dot" aria-hidden="true">` outside the inner `overflow-hidden` clip frame so callers' `class` and `Attributes` always target `<span data-slot="avatar">` consistently and toggling `ShowDot` does not remount `AvatarImage`. Static `Avatar.DotClasses(size, dotClass)` exposed. | TUnit dot rendering/toggle + Playwright LTR/RTL positioning |
| `BbAvatarImage` (`Source`, `Alt`, `Class`, `AdditionalAttributes`), hides on empty `Source` or `@onerror`, resets when `Source` changes | None | `AvatarImage`: `Prop<string?> Source = null`, `Prop<string?> Alt = null`, `Attributes` splatted onto `<img data-slot="avatar-image">`. Omits `<img>` when `Source` is null/whitespace or failed for the current `Source`. Resets error/loaded state via scoped `Effect` when `Source` changes. Notifies parent `Avatar` context on `load`/`error`/unmount. | TUnit empty/load/error/source-change/disposal + Playwright real image & broken image |
| `BbAvatarFallback` (`ChildContent`, `Class`, `AdditionalAttributes`), centered `bg-muted text-muted-foreground` fallback | None | `AvatarFallback`: `Slot? ChildContent`, `Attributes` splatted onto `<span data-slot="avatar-fallback">`. Automatically hides once sibling `AvatarImage` finishes loading (preventing duplicate screen-reader text alongside `img[alt]`) and shows while loading, on error, or without an image. Works standalone if no `Avatar` context exists. | TUnit fallback visibility lifecycle + Playwright + axe-core |
| `BbAvatarGroup` overlapping group (`-space-x-3`) with 2px `border-background` on child avatars | None | `AvatarGroup`: `Slot? ChildContent`, `Attributes` splatted onto `<div data-slot="avatar-group">`. Uses logical `[&>[data-slot=avatar]:not(:first-child)]:-ms-2` so overlap mirrors automatically in RTL without clipping two-letter initials. Provides `AvatarGroup.InGroup` context so child `Avatar`s apply `border-2 border-background`. | TUnit context propagation + Playwright LTR/RTL group layout |

### Deliberate Kit-convention adaptations from Blueprint

- **String variants instead of `AvatarSize` enum**: Matches Kit v0.2.0 (`Button`, `Badge`, etc.) where `Size` is a `Prop<string>` (`"sm"`, `"default"`, `"lg"`, `"xl"`) with fallback to `"default"`.
- **Attributes instead of separate `Class` parameter**: Matches Kit v0.2.0 (`Splat(Attributes, baseClass)`), where callers pass `class="..."` through `Attributes`.
- **Fallback hidden after `load`**: Prevents assistive tech from announcing both `img[alt]` and fallback initials simultaneously once the image has loaded, while keeping fallback visible during load, on error, and when no image is supplied.
- **Logical RTL overlap**: Replaces physical `-space-x-3` with logical `-ms-2` on non-first avatars so RTL mirrors cleanly and two-letter initials remain legible, plus `z-10` on status dots so dots never clip behind overlapping siblings.

## Registry and lifecycle

- **Registry entry**: `src/Components/Avatar/component.json` (`name: "avatar"`, `title: "Avatar"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/Avatar` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `Avatar.cs`, `AvatarImage.cs`, `AvatarFallback.cs`, `AvatarGroup.cs`.
- **State ownership & disposal**: `Avatar` provides a scoped `AvatarContext` (`Signal<string?> LoadedSource` and `Signal<Func<string?>?> ActiveSource`). `AvatarImage` owns local `failedSource` / `loadedSource` signals, registers an `Effect` on `Source` (auto-disposed with the component scope), and clears `AvatarContext` in `OnCleanup`. No external JS, no unmanaged handles, no async callbacks.
- **Accessibility & presentation**: Native `<img>` with `alt`, decorative status dot marked `aria-hidden="true"`, logical `end-0` / `-ms-3` for RTL, semantic Tailwind tokens (`bg-muted`, `text-muted-foreground`, `bg-primary`, `border-background`, `ring-background`) for light/dark themes.

## Verification

Verified on 2026-12-26 with .NET SDK `11.0.100`, `NwUi.Cli 0.2.0`, `NwUi 0.23.0`, `NwUi.Tailwind 0.2.0`, `NetWasm.Sdk 0.17.1`, `TUnit 1.95.10`, and `Microsoft.Playwright 1.63.0`:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Passed (0 errors; 1 transitive Aspire `YamlDotNet` advisory warning) |
| Published Docs showcase | `dotnet publish samples/NetWasmBlueprint.Docs/NetWasmBlueprint.Docs.csproj -c Release -o artifacts/docs-site` | Passed (0 warnings, 0.5 MB optimized Wasm) |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Passed (`index.json` + `avatar.json`) |
| Unit, manifest & CLI consumer tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | 10/10 passed (includes localhost HTTP `nwui init`, `registry add`, `list @blueprint`, `add button`, `add @blueprint/avatar`, namespace rewrite, consumer Release build, `diff`, edit preservation, `remove`, and 20 lifecycle cycles) |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | 3/3 passed (Chromium/Chrome, Firefox, WebKit: image load/fallback hide, error fallback, exact 32/40/48/64px sizes, LTR/RTL dot & group mirroring, interactive source/dot/size switches, runtime Kit theme switching via `ThemePicker`, dark mode, 20 route round-trips, zero uncaught page errors) |

### Skipped / pending checks

- **axe-core automated scan**: Not yet wired into `NetWasmBlueprint.BrowserTests`; pending.
- **Manual screen reader verification**: Pending.
- **Physical mobile device checks**: Pending.
- **Startup/size/paint benchmark deltas**: Pending baseline comparison fixture.
- **Registry hosting/publishing**: Not published (local `artifacts/registry` only).
