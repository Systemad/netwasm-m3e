# Research ledger and upgrade procedure

Reviewed 2026-12-25. Source snapshots are separate from the [installed CLI pin](../../dotnet-tools.json). Follow links at their recorded revisions. A commit on the default branch can postdate the latest package.

| Authority | Evidence | Consequence |
| --- | --- | --- |
| Runtime | [NetWasm 645f7f5](https://github.com/zion-sati/NetWasm/blob/645f7f52a71901bef66d8cebcc47ec0e7a85b4b3/README.md) | The supplied matengo/NetWasm URL failed. The [UI README](https://github.com/matengo/NetWasm.UI/blob/b030c0a2005465e232878db2b61e6a509ab483fb/README.md) points here. Reachability matters. Runtime member reflection, dynamic assembly loading and managed threading are outside the documented model. Test dependency paths in published Wasm. |
| Framework | [NetWasm.UI b030c0a](https://github.com/matengo/NetWasm.UI/tree/b030c0a2005465e232878db2b61e6a509ab483fb/docs) | [Compatibility](https://github.com/matengo/NetWasm.UI/blob/b030c0a2005465e232878db2b61e6a509ab483fb/docs/compatibility.md) pairs 0.23.x with NetWasm.Sdk 0.17.0, net10.0-netwasm and .NET SDK 10.0.3xx or 11.0.x. Candidate baseline only. Verify exact packages, supported browsers and license terms during bootstrap. |
| Registry | [Kit 0.2.0](https://github.com/matengo/NetWasm.UI.Kit/tree/8aa858311475b41e352ad82acacaefdc64122bdb) | CLI 0.2.0, NwUi [0.23.0, 0.24.0), NetWasm.Sdk 0.17.1 and Tailwind 4.3.5. Verify the consumer separately on .NET 11. |
| Historical reference | [Blaizio-NetWasm c1e76b8](https://github.com/james-j-li/blaizio-netwasm/blob/c1e76b83d842b56bf7be1f57ae2a3c8f4e575b80/PORTING.md) | Its source is Blaizio. Adopt family inventories, test doubles, a gallery and a recorded upstream revision. Its TypeScript compatibility bridge and CSS pipeline serve that source. No dependency on them here. |
| Behavior and design | [Blueprint 8e6d647](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src) | Read Components and Primitives together. Inspect [theming](https://github.com/blazorblueprintui/ui/blob/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/THEMING.md), NOTICE, LICENSE and TRADEMARK before reusing material. Track third-party assets separately. |

[Blueprint v4 API review and per-page callback index](blueprint-api.md)

## How Blaizio evolved

| Commit | Finding | Rule to retain |
| --- | --- | --- |
| [c7b1db7](https://github.com/james-j-li/blaizio-netwasm/commit/c7b1db7) | First slice included headless Base, a browser bridge into existing scripts, styled Ui, compiled CSS variables, Button, Dialog, gallery and smoke test. | Prove packaging and browser behavior together before increasing coverage. |
| [d849784](https://github.com/james-j-li/blaizio-netwasm/commit/d849784), [280b738](https://github.com/james-j-li/blaizio-netwasm/commit/280b738) | Popover introduced an anchor, AnchoredSurface and timers. Composite controls including Tabs followed. | Separate positioning from interaction policy. Extract a service against a real use case. |
| [624e948](https://github.com/james-j-li/blaizio-netwasm/commit/624e948) | UI 0.20 made Html.Splat apply baseClass even without extras. The extra Class call was removed. | Use native Splat. Test empty and populated attributes. Retire duplicated fallbacks. |
| [f22a23f](https://github.com/james-j-li/blaizio-netwasm/commit/f22a23f), [05a3584](https://github.com/james-j-li/blaizio-netwasm/commit/05a3584) | UI 0.22 and SDK 0.17 required no component edits. The team reported a site Wasm drop from 19,401,949 to 17,375,186 bytes. | Measure a fixed consumer before and after each paired upgrade. This is upstream data, no size promise for this library. |
| [942dcac](https://github.com/james-j-li/blaizio-netwasm/commit/942dcac) | Transitioning visibility delayed menu focus. A retry timer left Escape targeting the page. The fix synchronized first visibility and focus and asserted focus immediately. | Regression test the first visible frame. Waiting for focus before sending Escape hides this defect. |

## Reassess before adding a bridge

Read the pinned [component guide](https://github.com/matengo/NetWasm.UI/blob/b030c0a2005465e232878db2b61e6a509ab483fb/docs/components.md), [reactivity guide](https://github.com/matengo/NetWasm.UI/blob/b030c0a2005465e232878db2b61e6a509ab483fb/docs/reactivity.md) and [interop guide](https://github.com/matengo/NetWasm.UI/blob/b030c0a2005465e232878db2b61e6a509ab483fb/docs/js-interop.md). Native Portal retains logical ownership. A detached second application root would require rebuilding that ownership. Context and scoped cleanup already cover family state and subscriptions. Positioning, modality and chart engine lifetime remain application responsibilities. These are design conclusions, distinct from the confirmed Splat removal.

Check [live event changes](https://github.com/matengo/NetWasm.UI/commit/7403d02) and [initial select binding](https://github.com/matengo/NetWasm.UI/commit/bac327c) against the installed package before adding event adapters or deferred selection. Neither merge alone proves availability in a release.

## Repeatable update review

At each release candidate and before touching a family, compare its last verified SHA with a newly resolved SHA. Use a separate clean checkout per upstream. Record full SHAs from git rev-parse. For example, in PowerShell with $old and $new set to those SHAs run

```powershell
git log --oneline "$old..$new" -- $paths
git diff --stat $old $new -- $paths
git diff $old $new -- $paths
```

Set $paths to a PowerShell array including the family, shared primitives, styles, scripts, tests and docs. Also review repository-wide release notes and breaking changes. Check for moved files when a result looks empty.

1. For Kit, compare the CLI catalog, manifests, namespace rewriting, themes and existing coverage. Check consumer updates with `dotnet nwui diff`. For runtime and UI, review SDK compatibility, package changes, browser support, trimming, lifecycle and interop. Run the existing suite against both bundles under identical conditions.
2. For Blueprint, map each API, token, keyboard, touch and rendering change to an affected contract row. For Blaizio, inspect fixes and tests for transferable failure cases.
3. Record date, old/new SHA, affected families, adopt/defer/irrelevant decision, rationale, test evidence and revisit condition. Add a failing regression before changing a workaround. Remove it only when the supported baseline passes without it.
4. Advance each family’s verified SHA only after acceptance. Keep review candidates separate. Future automation may draft this report and suggested tests. No scheduled job or automatic imports are configured.
