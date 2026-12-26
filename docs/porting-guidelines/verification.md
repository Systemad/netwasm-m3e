# Acceptance checks

Follow the [registry build](../../README.md#build-the-registry). Run TUnit and Playwright .NET against a published .NET 11 consumer once a family exists. The matrix below applies as families are implemented. Skipped or blocked = pending. Explain exclusions.

| Layer | Assertions |
| --- | --- |
| Registry | Validate index, sources and dependencies. Install alongside official Kit entries from an authorized HTTPS test endpoint. Verify namespace rewriting, rebuild, diff, preservation of edited files and removal. |
| NwUi.Testing + TUnit | Defaults, attributes, callback order/count, rejected and external changes, independent axes, disabled actions, isolated roots, no stale handlers |
| Published consumer | Clean restore/build/test/publish, HTTP asset resolution, AOT paths, console errors, transfer and timing deltas, no chart downloads on unrelated routes |
| Playwright | Supported Chromium/Firefox/WebKit targets, role/name locators, active element, DOM properties, ARIA and events. Synchronize on events or frames. |
| Presentation | Desktop keyboard, phone touch, RTL, zoom, light/dark, forced colors, reduced motion. Compare screenshots at fixed fonts, scale and viewport. |
| Accessibility | Run axe on open and closed states in light/dark and LTR/RTL. Record screen reader and browser versions for manual name, role, value, reading order and announcement checks. |
| Lifecycle | 20 mount/unmount or open/close cycles plus mid-action navigation. Compare handles, portals, locks and callbacks to baseline. |
| Hardware | Verify gesture, virtual keyboard and scroll behavior on physical devices before claiming support. |

## Performance evidence

Use the [pinned upstream methods](../architecture/baseline.md#published-showcase) separately from functional tests. Record source revision, workload, sampling, clock boundaries and deviations. Never time a Playwright assertion as an interaction. Leave unsupported metrics pending.

## Risk-specific scenarios

| Family | Action and observable result |
| --- | --- |
| Button | Exercise native button and link branches, loading and disabled states. Check form submission, href, keyboard activation, one callback and no nested focus stops. |
| Input | Type, paste, compose with an IME, reject an edit, reset a form and update externally. Check live value, caret, label and error association. |
| Tabs | Arrow through disabled and reordered parts, test Home/End, orientation, RTL and activation policy. Verify one tab stop, linked panel and focus after removal. |
| Dialog | Open nested layers, Tab both ways, Escape once, reopen during exit and remove opener. Check names, background isolation, focus fallback and final scroll restoration. |
| DropdownMenu | Send Escape at first visibility without waiting for focus. Test typeahead, submenu return, outside pointer, scroll and viewport edges. Check focus and placement after each. |
| Select | Preselect before options mount, remove selected option, switch between list and sheet while open, reject changes and dismiss. Check one active surface, accessible title, label and one request per action. |
| Drawer | Reject invalid fractions and indexes. Drag slowly and fling from each snap point, reverse direction, scroll inner content, cancel pointer and rotate. Verify threshold behavior, capture release and keyboard/button alternatives. |
| Chart | Resize a hidden then visible host, replace series, switch theme and culture, test empty/loading/error and unmount during updates. Assert one live instance, bounded update count, no stale series and equivalent readable data. |

For a defect first reproduce it against the previous implementation. Keep the regression test. Attach trace or screenshot paths and the failing browser to the family record. A visual match alone cannot establish behavior.
