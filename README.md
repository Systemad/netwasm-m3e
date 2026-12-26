<img src="assets/icon.svg" width="64" height="64" alt="">

# NetWasmBlueprint

Third-party source registry for [NetWasm.UI.Kit](https://github.com/matengo/NetWasm.UI.Kit). Blueprint supplies feature requirements for gaps in the Kit. Consumers install official components directly with `dotnet nwui add`.

**27 local components (`@blueprint/appbar`, `@blueprint/aspectratio`, `@blueprint/avatar`, `@blueprint/bottomnav`, `@blueprint/breadcrumb`, `@blueprint/buttongroup`, `@blueprint/chip`, `@blueprint/descriptionlist`, `@blueprint/empty`, `@blueprint/image`, `@blueprint/item`, `@blueprint/kbd`, `@blueprint/navtabs`, `@blueprint/notificationbadge`, `@blueprint/pagination`, `@blueprint/progress`, `@blueprint/rating`, `@blueprint/scrollarea`, `@blueprint/sectionheader`, `@blueprint/slider`, `@blueprint/spinner`, `@blueprint/stepper`, `@blueprint/table`, `@blueprint/timeinput`, `@blueprint/timeline`, `@blueprint/toggle`, `@blueprint/typography`), unpublished.** [Registry metadata](src/Components/registry.json) targets NwUi 0.23.x. The planned registry alias is `blueprint`. No hosted HTTPS endpoint yet.

## Run Docs Showcase

Run the Aspire AppHost (which launches `dotnet nwui-dev` for `samples/NetWasmBlueprint.Docs` on `http://localhost:8765`):

```sh
dotnet run --project samples/NetWasmBlueprint.AppHost/NetWasmBlueprint.AppHost.csproj --launch-profile http
```

## Verify tooling

Use the .NET SDK pinned in [global.json](global.json). Run from the repository root.

```sh
dotnet tool restore
dotnet nwui --version
dotnet nwui list
```

The local [tool manifest](dotnet-tools.json) pins NwUi.Cli 0.2.0. The list shows the bundled Kit catalog.

## Build the registry

After the first component folder contains a valid `component.json`, run the [official builder](https://github.com/matengo/NetWasm.UI.Kit/blob/v0.2.0/docs/registry.md).

```sh
dotnet nwui registry build src/Components artifacts/registry
```

An empty registry produces no index. Publish only verified output to HTTPS. The CLI installs source into the consumer's project.

[Architecture](docs/architecture/README.md) ? [Inventory](docs/components/inventory.md) ? [Porting](docs/porting-guidelines/README.md) ? [Verification](docs/porting-guidelines/verification.md) ? [Upstream research](docs/upstream/README.md)
