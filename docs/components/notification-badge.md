# NotificationBadge

## Evidence

- **Scope**: `NotificationBadge` (installed as `@blueprint/notificationbadge`).
- **Status**: Implemented; awaiting batch build, unit, CLI consumer, and browser verification.
- **Kit coverage**: Checked `NwUi.Cli 0.2.0` (`8aa858311475b41e352ad82acacaefdc64122bdb`). Kit provides inline `Badge` only; no corner-anchored overlay `NotificationBadge` exists in the 29 bundled Kit families or `NwUi.Primitives`. Decision: new standalone registry component.
- **Blueprint source**:
  - Live v4 API reference: [`notification-badge.txt`](https://blazorblueprintui.com/llms/components/notification-badge.txt).
- **Licenses**: NetWasm.UI.Kit and Blazor Blueprint are MIT-licensed; implementation is clean-room native NetWasm.UI following Kit v0.2.0 conventions with zero custom JavaScript.
- **Missing evidence**: Batch build, unit tests, CLI install tests, Playwright browser checks, axe-core scans, manual screen reader verification, and physical mobile device checks remain pending.

## Contract

| Blueprint part and behavior | Kit coverage | Decision and public API | Test |
| --- | --- | --- | --- |
| `BbNotificationBadge` wrapper decorating `ChildContent` with corner indicator | None | `NotificationBadge` in `NetWasmBlueprint`: `<span data-slot="notification-badge" data-variant="..." data-state="visible|hidden" class="relative inline-flex shrink-0">` wrapping `ChildContent` and a conditionally rendered `<span data-slot="notification-badge-indicator" role="status" aria-label="...">` anchored at `top-0 end-0 -translate-y-1/2 translate-x-1/2 rtl:-translate-x-1/2`. | TUnit count, overflow, dot, label, zero/hidden visibility, variants, RTL logical positioning |
| Count, overflow cap, zero visibility, dot mode, variants, optional text label | None | `Prop<int?> Count`, `Prop<int> Max = 99`, `Prop<bool> Dot = false`, `Prop<bool> ShowZero = false`, `Prop<bool> Hidden = false`, `Prop<string> Variant = "destructive"` (`destructive`, `default`, `secondary`), `Prop<string?> Label`, `Slot? ChildContent`. | TUnit reactive updates across all props and 20 lifecycle cycles |

### Deliberate Kit-convention adaptations from Blueprint

- **Logical top-end positioning with RTL transform counterpart**: Anchors the indicator with `top-0 end-0 -translate-y-1/2 translate-x-1/2 rtl:-translate-x-1/2` so the badge flips naturally to the top-start visual edge under `dir="rtl"`.
- **Zero globalization overhead**: Formats counts and `Max+` overflow strings using `int.ToString()` concatenation instead of `CultureInfo` or `string.Format`, keeping NetWasm output compact.
- **Optional short text `Label` prop**: Supports text callouts such as `"NEW"` in addition to numeric counts and activity dots without requiring separate badge components.
- **String `Variant` prop**: Supports `"destructive"` (default), `"default"`, and `"secondary"` via Kit v0.2.0 string prop conventions.

## Registry and lifecycle

- **Registry entry**: `src/Components/NotificationBadge/component.json` (`name: "notificationbadge"`, `title: "NotificationBadge"`, `dependencies.nuget: ["NwUi"]`, `registryDependencies: []`).
- **Installed path**: `Components/UI/@blueprint/NotificationBadge` under consumer namespace `<Consumer>.Blueprint` (rewritten from `NetWasmBlueprint`).
- **Files**: `NotificationBadge.nwui`.
- **State ownership & disposal**: Stateless decorative wrapper with reactive `Prop<T>` bindings; conditional indicator span mounts and unmounts cleanly without remounting `ChildContent`. Zero custom JS, zero unmanaged handles.
- **Accessibility & presentation**: Indicator uses `role="status"` and a descriptive `aria-label` (retaining the full uncapped count when displaying `99+`, or `"Unread notifications"` in dot mode), marks the visual count text `aria-hidden="true"`, and sets `pointer-events-none` so pointer activation always passes through to the decorated control.

## Verification

Pending batch verification run:

| Check | Command | Result |
| --- | --- | --- |
| Release solution build | `dotnet build NetWasmBlueprint.slnx -c Release` | Pending |
| Registry build | `dotnet nwui registry build src/Components artifacts/registry` | Pending |
| Unit & manifest tests | `dotnet run --project tests/NetWasmBlueprint.Tests/NetWasmBlueprint.Tests.csproj -c Release` | Pending |
| Playwright browser tests | `dotnet run --project tests/NetWasmBlueprint.BrowserTests/NetWasmBlueprint.BrowserTests.csproj -c Release` | Pending |
