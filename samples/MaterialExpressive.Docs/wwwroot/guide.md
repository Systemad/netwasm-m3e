# MaterialExpressive — Guide for Agents

MaterialExpressive is a pure **Material Design 3 Expressive** component library (62 components) and `NetWasm.UI.Kit` source registry for **NetWasm.UI** (`NwUi` 0.24.0), compiled from C# to WebAssembly with Tailwind CSS v4 and zero component JavaScript.

## Setup & Installing Components

```bash
dotnet nwui registry add m3e https://systemad.github.io/material-expressive/r
dotnet nwui add @m3e/mdtheme @m3e/mdbutton
```

With `dotnet nwui mcp` running in an app that has `@m3e` registered:
- Use `llms.txt` to discover component names (built-in `search` only lists `@nwui/*`).
- Call `view` with `"name": "@m3e/<component>"` to inspect live parameters and source.
- Call `add` with `"names": ["@m3e/<component>"]` to copy editable source into the app.

## Styling Rules (Material Design 3 Expressive)

- **Tokens only:** Style exclusively with `--m3-*` CSS custom properties (`bg-m3-surface`, `bg-m3-surface-container-low`, `text-m3-on-surface`, `bg-m3-primary-container`, `border-m3-outline-variant`, etc.) from `src/Styles/m3.css` and Tailwind CSS v4 utilities.
- **RTL parity:** Always use CSS logical properties (`ms-`, `me-`, `ps-`, `pe-`, `start-`, `end-`, `rounded-s-`, `rounded-e-`, `text-start`, `text-end`). Pair any horizontal `translate-x-*` with an `rtl:` counterpart.
- **Spring corner morphing:** On pill controls that morph corners on press/select, use exact half-height radii (e.g. `rounded-[20px]` for `h-10`, `rounded-[28px]` for `h-14`), never `rounded-full` (`9999px`), so CSS transitions interpolate smoothly.
- **Dynamic color:** `MdTheme.GenerateCss(...)` generates all 26 M3 2025 Expressive OKLCH color roles in pure C# from any hex seed, scheme (`tonal-spot`, `expressive`, `vibrant`, `fidelity`, `content`, `neutral`, `monochrome`, `fruit-salad`, `rainbow`), contrast (`standard`, `medium`, `high`), and light/dark mode.

## `.nwui` Syntax & Common Pitfalls

- **Named slots:** Always use `<template slot="Name">...</template>`. Never write `<slot:Name>` (it renders as a literal HTML element).
- **Reactive state:** Use `Signal<T>` for mutable state and `@prop` for reactive component inputs.
- **Single root in branches:** `@if` / `@else` branches must return a single root element (wrap bare slots in `<span class="contents">@render(Slot)</span>`).
- **Loops inside conditionals:** `@foreach` cannot be the sole child of an `@if` block (`NWUI002`); wrap in `<div class="contents">` or iterate directly inside an element.
- **Overlays & accessibility:** Prefer `NwUi.Primitives` (`Dialog`, `AlertDialog`, `Menu`, `Select`, `Popover`, `Tooltip`, `Accordion`, `Disclosure`, `Command`) instead of custom JS portals.

## Further Reading

- [MaterialExpressive Index](https://systemad.github.io/material-expressive/llms.txt)
- [Complete Single-File Reference](https://systemad.github.io/material-expressive/llms-full.txt)
- [NetWasm.UI Framework Docs](https://matengo.github.io/NetWasm.UI/llms.txt)