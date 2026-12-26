# Highlighter

Candidate for `@blueprint/highlighter`. Mark literal search matches while preserving the original text.

## Evidence and contract

Compared with [BbHighlighter at 8e6d647](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Highlighter). Kit has no text matching part. The scanner uses ordinal matching with optional case sensitivity, preserves source casing and emits non-overlapping marks. Whole-word and multiple-query modes are outside this subset.

## Registry and lifecycle

Standalone NwUi 0.23.0 sources for Kit 0.2.0 (8aa8583). No additional packages, scripts or copied assets. See the [upstream ledger](../upstream/README.md) for revisions. Attributes are forwarded to native elements. No owned event handlers or persistent state.

## Verification

The registry builder, [unit tests](../../tests/NetWasmBlueprint.Tests/HighlighterTests.cs) and Chromium rendering of the [example](../../samples/NetWasmBlueprint.Docs/Pages/HighlighterPage.nwui) passed locally with SDK 11.0.100. See [browser checks](../../tests/NetWasmBlueprint.BrowserTests/AccessibilityTests.cs). Fresh HTTPS installation, published consumer, lifecycle stress, cross-browser, manual assistive technology and hardware checks remain pending.
