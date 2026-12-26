# Marker

Candidate for `@blueprint/marker`. Pair compact labels with dots or icons in a legend.

## Evidence and contract

Compared with [BbMarker at 8e6d647](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Marker). Kit Badge provides a compact label. This inline annotation supports separate icon and content slots, with an empty icon rendering a decorative dot. The label carries the meaning. Blueprint's polymorphic element and navigation options are outside this subset.

## Registry and lifecycle

Standalone NwUi 0.23.0 sources for Kit 0.2.0 (8aa8583). No additional packages, scripts or copied assets. See the [upstream ledger](../upstream/README.md) for revisions. Attributes are forwarded to native elements. No owned event handlers or persistent state.

## Verification

The registry builder, [unit tests](../../tests/NetWasmBlueprint.Tests/MarkerTests.cs) and Chromium rendering of the [example](../../samples/NetWasmBlueprint.Docs/Pages/MarkerPage.nwui) passed locally with SDK 11.0.100. See [browser checks](../../tests/NetWasmBlueprint.BrowserTests/AccessibilityTests.cs). Fresh HTTPS installation, published consumer, lifecycle stress, cross-browser, manual assistive technology and hardware checks remain pending.
