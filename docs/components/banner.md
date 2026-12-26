# Banner

Candidate for `@blueprint/banner`. Announce service changes with optional actions and dismissal.

## Evidence and contract

Native addition to the [inventory](inventory.md). Kit Alert covers static callouts. Banner adds a full-width strip with actions and dismissal. Warning and destructive notices use alert semantics. Other notices use status. Dismissal updates Open, then calls OnOpenChange(false) and OnDismiss synchronously. An external change is silent.

## Registry and lifecycle

Standalone NwUi 0.23.0 sources for Kit 0.2.0 (8aa8583). No additional packages, scripts or copied assets. See the [upstream ledger](../upstream/README.md) for revisions. Attributes are forwarded to native elements. State is local unless the caller supplies a signal. Callbacks are synchronous without cancellation.

## Verification

The registry builder, [unit tests](../../tests/NetWasmBlueprint.Tests/BannerTests.cs) and Chromium rendering of the [example](../../samples/NetWasmBlueprint.Docs/Pages/BannerPage.nwui) passed locally with SDK 11.0.100. See [browser checks](../../tests/NetWasmBlueprint.BrowserTests/AccessibilityTests.cs). Fresh HTTPS installation, published consumer, lifecycle stress, cross-browser, manual assistive technology and hardware checks remain pending.
