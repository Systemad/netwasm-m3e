# Architecture (Material Design 3 Expressive)

## Token Layer ([src/Styles/m3.css](../../src/Styles/m3.css))
- **Color roles (26)**: `primary*`, `secondary*`, `tertiary*`, `error*`, `surface`, `surface-dim`, `surface-bright`, `surface-container-{lowest,low,default,high,highest}`, `on-surface`, `on-surface-variant`, `outline`, `outline-variant`. Mapped via Tailwind v4 `@theme inline` (`bg-m3-*`, `text-m3-*`, `border-m3-*`).
- **Corner scale (10 steps)**: `0 / 4 / 8 / 12 / 16 / 20 / 28 / 32 / 48 / full` (`rounded-m3-*`). Pill controls that morph on press/toggle use exact half-height radii (`rounded-[16px]` / `20px` / `28px` / `32px` / `40px`) so CSS spatial springs animate smoothly without stalling or overshooting to `0px`.
- **Motion springs (6)**: Official web `cubic-bezier` fallbacks for `fast/default/slow` × `spatial` (bouncy) and `effects` (no overshoot, color/opacity only). Product-level toggle via `[data-m3-motion="standard"]`.
- **Elevations**: `--m3-elevation-1..3` (`shadow-m3-1..3`).

## Dynamic Theme Engine ([MdTheme.cs](../../src/Components/MdTheme/MdTheme.cs))
- Pure C# OKLCH generator (zero JS, no `CultureInfo`).
- Accepts any `#RRGGBB` hex or `(hue, chroma)` seed, generates all 26 color roles across **9 official M3 scheme variants** (`tonal-spot`, `expressive`, `vibrant`, `neutral`, `monochrome`, `fidelity`, `content`, `rainbow`, `fruit-salad`), **3 contrast levels** (`standard`, `medium`, `high`), and light/dark mode.

## Component Conventions
- Namespace `NetWasmBlueprint` (rewritten automatically by `dotnet nwui add`).
- `Md*` prefix avoids collisions with `NwUi` routing (`Link`) and `NwUi.Kit` components.
- Controlled `Signal<T>?` + uncontrolled `Default*` + `Action<T>? On*Change` callbacks.
- Logical CSS properties only (`LogicalPropertyTests` enforced).
