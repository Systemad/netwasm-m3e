# Link

Candidate for `@blueprint/link`. Style internal, external and unavailable links.

## Evidence and contract

Compared with [BbLink at 8e6d647](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Link). Kit Button's link variant styles a button. This anchor removes href while disabled and adds a new-tab hint and safe rel for External. Use `@using StyledLink = NetWasmBlueprint.Link` in templates because Link is reserved for routing. Blueprint's icon and click callback are outside this subset.

## Registry and lifecycle

Standalone NwUi 0.23.0 sources for Kit 0.2.0 (8aa8583). No additional packages, scripts or copied assets. See the [upstream ledger](../upstream/README.md) for revisions. Attributes are forwarded to native elements. No owned event handlers or persistent state.

## Verification

The registry builder, [unit tests](../../tests/NetWasmBlueprint.Tests/LinkTests.cs) and Chromium rendering of the [example](../../samples/NetWasmBlueprint.Docs/Pages/LinkPage.nwui) passed locally with SDK 11.0.100. See [browser checks](../../tests/NetWasmBlueprint.BrowserTests/AccessibilityTests.cs). Fresh HTTPS installation, published consumer, lifecycle stress, cross-browser, manual assistive technology and hardware checks remain pending.
