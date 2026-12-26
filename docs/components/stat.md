# Stat

Candidate for `@blueprint/stat`. Show a metric with its trend and comparison period.

## Evidence and contract

Native addition to the [inventory](inventory.md). Kit Card supplies a surface. Stat adds label, value, description, icon and directional delta parts. Use plain inside an existing card. Provide a meaningful comparison period and signed change in the content.

## Registry and lifecycle

Standalone NwUi 0.23.0 sources for Kit 0.2.0 (8aa8583). No additional packages, scripts or copied assets. See the [upstream ledger](../upstream/README.md) for revisions. Attributes are forwarded to native elements. No owned event handlers or persistent state.

## Verification

The registry builder, [unit tests](../../tests/NetWasmBlueprint.Tests/StatTests.cs) and Chromium rendering of the [example](../../samples/NetWasmBlueprint.Docs/Pages/StatPage.nwui) passed locally with SDK 11.0.100. See [browser checks](../../tests/NetWasmBlueprint.BrowserTests/AccessibilityTests.cs). Fresh HTTPS installation, published consumer, lifecycle stress, cross-browser, manual assistive technology and hardware checks remain pending.
