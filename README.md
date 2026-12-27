# NetWasm M3E (`explore/m3-expressive`)

Personal **Material Design 3 Expressive** component registry for [NetWasm.UI](https://github.com/matengo/NetWasm.UI).

Built on **[NetWasm](https://github.com/matengo/NetWasm)**, **[NetWasm.UI](https://github.com/matengo/NetWasm.UI)**, and **[NetWasm.UI.Kit](https://github.com/matengo/NetWasm.UI.Kit)** (`v0.3.0`) — all credit for the runtime, UI framework, CLI, Tailwind pipeline, and registry tooling belongs to those projects. Design spec and web references: [google-m3-expressive-design-skill](https://github.com/abhixv/google-m3-expressive-design-skill) and [matraic/m3e](https://github.com/matraic/m3e).

## What's in this branch

- **Tokens**: [src/Styles/m3.css](src/Styles/m3.css) — 26 M3 tonal color roles, 10-step Expressive corner radii, 6 spatial/effects spring curves (`expressive` & `standard`), M3 elevations.
- **Registry (`src/Components/`, 8 entries)**: `mdtheme`, `mdbutton`, `mdbuttongroup`, `mdswitch`, `mdcard`, `mdtabs`, `mdbadge`, `mdchip`.
- **Dynamic Theme Engine**: Pure C# OKLCH generator in `MdTheme` supporting any seed color, all 9 official M3 scheme variants (`tonal-spot`, `expressive`, `vibrant`, `neutral`, `monochrome`, `fidelity`, `content`, `rainbow`, `fruit-salad`), and 3 contrast levels (`standard`, `medium`, `high`).

## Local dev

```sh
# Docs showcase & Dynamic Theme Studio (http://localhost:8765)
dotnet run --project samples/NetWasmBlueprint.AppHost/NetWasmBlueprint.AppHost.csproj --launch-profile http

# Build registry JSON locally
dotnet tool restore
dotnet nwui registry build src/Components artifacts/registry
```

[Roadmap](TODO.md) · [Architecture](docs/architecture/README.md) · [Inventory](docs/components/inventory.md) · [Porting](docs/porting-guidelines/README.md) · [Verification](docs/porting-guidelines/verification.md) · [Upstream](docs/upstream/README.md)
