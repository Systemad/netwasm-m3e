# SegmentedControl

Candidate for `@blueprint/segmentedcontrol`. Choose one option from a compact set of related views.

## Evidence and contract

Native addition to the [inventory](inventory.md). Kit RadioGroup provides radio selection. The segmented presentation uses a named native radio set with a shared track, label slots and per-item disabled state. Selection writes Value before OnValueChange. External changes are silent. Supply an accessible name on the group.

## Registry and lifecycle

Standalone NwUi 0.23.0 sources for Kit 0.2.0 (8aa8583). No additional packages, scripts or copied assets. See the [upstream ledger](../upstream/README.md) for revisions. Attributes are forwarded to native elements. State is local unless the caller supplies a signal. Callbacks are synchronous without cancellation.

## Verification

The registry builder, [unit tests](../../tests/NetWasmBlueprint.Tests/SegmentedControlTests.cs) and Chromium rendering of the [example](../../samples/NetWasmBlueprint.Docs/Pages/SegmentedControlPage.nwui) passed locally with SDK 11.0.100. See [browser checks](../../tests/NetWasmBlueprint.BrowserTests/AccessibilityTests.cs). Fresh HTTPS installation, published consumer, lifecycle stress, cross-browser, manual assistive technology and hardware checks remain pending.
