# NetWasm M3E

A **Material Design 3 Expressive** component library and source registry for [NetWasm.UI](https://github.com/matengo/NetWasm.UI).

**Live Docs & Theme Studio**: https://systemad.github.io/netwasmblueprint/

Built on **[NetWasm](https://github.com/matengo/NetWasm)** (`0.18.1`), **[NetWasm.UI](https://github.com/matengo/NetWasm.UI)** (`0.24.0`), and **[NetWasm.UI.Kit](https://github.com/matengo/NetWasm.UI.Kit)** (`0.4.0`) — all credit for the WebAssembly runtime, reactive UI framework, headless primitives, CLI, Tailwind pipeline, and registry tooling belongs to those projects. Material Design 3 Expressive spec and web references: [google-m3-expressive-design-skill](https://github.com/abhixv/google-m3-expressive-design-skill) and [matraic/m3e](https://github.com/matraic/m3e).

## Install

```sh
dotnet nwui registry add blueprint https://systemad.github.io/netwasmblueprint/r
dotnet nwui add @blueprint/mdtheme @blueprint/mdbutton
```

## Highlights

- **44 M3 Expressive registry components** (`src/Components/`): actions, inputs & selection, adaptive navigation & shell, overlays & feedback, and data & layout (`MdGrid`, `MdSurface`, `MdDataTable`, `MdCarousel`, wavy `MdProgress`, etc.).
- **Pure M3 tokens** ([src/Styles/m3.css](src/Styles/m3.css)): 26 tonal OKLCH color roles, 10-step Expressive corner radii, 6 spatial/effects spring curves (`expressive` & `standard`), elevations, and RTL logical properties.
- **Dynamic Theme Engine** (`MdTheme`): pure C# OKLCH generator (zero JS) supporting any hex seed, all 9 official M3 scheme variants, 3 contrast levels, and light/dark modes.

## Local dev

```sh
# Docs showcase & Dynamic Theme Studio (http://localhost:8765)
dotnet run --project samples/NetWasmBlueprint.AppHost/NetWasmBlueprint.AppHost.csproj --launch-profile http

# Build registry JSON locally
dotnet tool restore
dotnet nwui registry build src/Components artifacts/registry
```

[Roadmap](TODO.md) · [Architecture](docs/architecture/README.md) · [Inventory](docs/components/inventory.md) · [Porting](docs/porting-guidelines/README.md) · [Verification](docs/porting-guidelines/verification.md) · [Upstream](docs/upstream/README.md)
