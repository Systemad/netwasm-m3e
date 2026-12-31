# Architecture (Material Design 3 Expressive)

## Token Layer ([src/Styles/m3.css](../src/Styles/m3.css))
- **Color roles (26)**: `primary*`, `secondary*`, `tertiary*`, `error*`, `surface`, `surface-dim`, `surface-bright`, `surface-container-{lowest,low,default,high,highest}`, `on-surface`, `on-surface-variant`, `outline`, `outline-variant`, plus dynamic OKLCH chart roles (`--m3-chart-1..5`, `--m3-chart-grid`). Mapped via Tailwind v4 `@theme inline` (`bg-m3-*`, `text-m3-*`, `border-m3-*`).
- **Corner scale (10 steps)**: `0 / 4 / 8 / 12 / 16 / 20 / 28 / 32 / 48 / full` (`rounded-m3-*`). Pill controls that morph on press/toggle use exact half-height radii (`rounded-[16px]` / `20px` / `28px` / `32px` / `40px`) so CSS spatial springs animate smoothly without stalling or overshooting to `0px`.
- **Motion springs (6)**: Official web `cubic-bezier` fallbacks for `fast/default/slow` × `spatial` (bouncy) and `effects` (no overshoot, color/opacity only). Product-level toggle via `[data-m3-motion="standard"]`.
- **Elevations**: `--m3-elevation-1..3` (`shadow-m3-1..3`).

## Dynamic Theme Engine ([MdTheme.cs](../src/Components/MdTheme/MdTheme.cs))
- Pure C# OKLCH generator (zero JS, no `CultureInfo`).
- Accepts any `#RRGGBB` hex or `(hue, chroma)` seed, generates all 26 color roles and 5 chart roles across **9 official M3 scheme variants** (`tonal-spot`, `expressive`, `vibrant`, `neutral`, `monochrome`, `fidelity`, `content`, `rainbow`, `fruit-salad`), **3 contrast levels** (`standard`, `medium`, `high`), and light/dark mode.

## Component Conventions
- Namespace `MaterialExpressive` (rewritten automatically by `dotnet nwui add`).
- `Md*` prefix avoids collisions with `NwUi` routing (`Link`) and `NwUi.Kit` components.
- Prefer `NwUi.Primitives` for overlays, dialogs, menus, selects, tabs, and popovers; keep zero component JS unless strictly required.
- Controlled `Signal<T>?` + uncontrolled `Default*` + `Action<T>? On*Change` callbacks (plus `Field<T>` where applicable).
- CSS logical properties only (`LogicalPropertyTests` enforced).

## Verification

```sh
# Build registry JSON locally
dotnet nwui registry build src/Components artifacts/registry

# Unit, manifest, logical-property & CLI install tests (Debug)
dotnet run --project tests/MaterialExpressive.Tests/MaterialExpressive.Tests.csproj -c Debug

# Playwright live interaction + axe-core WCAG AA scan (light, dark, RTL)
dotnet run --project tests/MaterialExpressive.BrowserTests/MaterialExpressive.BrowserTests.csproj -c Debug -- --treenode-filter "/*/*/AccessibilityTests/*"
```

## Upstream References

| Reference | Version / Branch | Role |
| --- | --- | --- |
| [NetWasm](https://github.com/matengo/NetWasm) | SDK `0.18.1` | WebAssembly AOT compiler |
| [NetWasm.UI](https://github.com/matengo/NetWasm.UI) | `NwUi` / `NwUi.Primitives` `0.24.0` | Signal-driven UI runtime & headless primitives |
| [NetWasm.UI.Kit](https://github.com/matengo/NetWasm.UI.Kit) | `NwUi.Cli` / `NwUi.Tailwind` / `NwUi.Icons` `0.4.0` | Registry builder, CLI, Tailwind v4 pipeline, Lucide icons |
| [google-m3-expressive-design-skill](https://github.com/abhixv/google-m3-expressive-design-skill) | `main` | M3 Expressive tokens, dp geometry, motion springs, color roles |
| [matraic/m3e](https://github.com/matraic/m3e) | `main` | M3 Expressive web component & dynamic theme reference |
| [material-components/material-web](https://github.com/material-components/material-web) | maintenance mode | Secondary M3 ARIA / elevation reference |
