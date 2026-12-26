# NetWasmBlueprint

Personal third-party component registry extending [NetWasm.UI.Kit](https://github.com/matengo/NetWasm.UI.Kit) with extra components inspired by [Blazor Blueprint](https://github.com/blazorblueprintui/ui).

Built on **[NetWasm](https://github.com/matengo/NetWasm)**, **[NetWasm.UI](https://github.com/matengo/NetWasm.UI)**, and **[NetWasm.UI.Kit](https://github.com/matengo/NetWasm.UI.Kit)** — all credit for the runtime, UI framework, CLI, Tailwind pipeline, and design token system belongs to those projects.

## Use in an app

```sh
dotnet nwui init
dotnet nwui registry add blueprint https://systemad.github.io/netwasmblueprint/r
dotnet nwui list @blueprint
dotnet nwui add @blueprint/segmentedcontrol @blueprint/stat @blueprint/banner
```

## Verify tooling

Use .NET 11. Run `dotnet tool restore` then `dotnet nwui --version` (0.2.0).

## Local dev

```sh
# Docs showcase (http://localhost:8765)
dotnet run --project samples/NetWasmBlueprint.AppHost/NetWasmBlueprint.AppHost.csproj --launch-profile http

# Build registry JSON locally
dotnet nwui registry build src/Components artifacts/registry
```

[Docs showcase](https://systemad.github.io/netwasmblueprint/) · [Inventory](docs/components/inventory.md) · [Architecture](docs/architecture/README.md)
