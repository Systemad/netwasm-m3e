# Porting a Blueprint family

## 1. Check Kit coverage

Read the [architecture](../architecture/README.md), [inventory](../components/inventory.md) and [ledger](../upstream/README.md). Run `dotnet nwui list` and inspect the nearest Kit source, examples, primitive and tests. Choose direct use, composition, extension or defer. Stop if Kit satisfies the request.

## 2. Specify parity

Read the [API references](../upstream/blueprint-api.md) and pinned Blueprint components, primitives, styles, assets and tests. Fill in the [record](../components/template.md). Track each behavior, including async failure, cancellation, focus, mobile and accessible alternatives. Identify missing evidence.

## 3. Plan the registry entry

Map the gap to Kit conventions, dependencies, public names, CLI installation, examples and [checks](verification.md). Review licenses. Stop here for planning. Obtain explicit implementation scope before adding source.

## 4. Implement the authorized delta

Follow the [Kit checklist](https://github.com/matengo/NetWasm.UI.Kit/blob/v0.2.0/docs/components.md#checklist) for source, manifest, summaries and tests. Keep consumer examples and tests outside the installed folder. Avoid unrelated infrastructure.

## 5. Verify

[Build](../../README.md#build-the-registry), inspect the generated catalog and verify consumer installation. Record results, limitations and revisions. Update the inventory only for demonstrated coverage. Publishing is separate.
