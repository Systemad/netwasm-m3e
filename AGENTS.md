# NetWasm M3E

- Pure **Material Design 3 Expressive** component library & registry using the official `NetWasm.UI.Kit` (`0.4.0`) source-registry format on `NwUi` `0.24.0`. Read [architecture](docs/architecture/README.md) and [upstream](docs/upstream/README.md).
- Style exclusively with `--m3-*` tokens from [src/Styles/m3.css](src/Styles/m3.css) and Tailwind v4 utilities. Use CSS logical properties (`ms-`, `me-`, `ps-`, `pe-`, `start-`, `end-`, `rounded-s-`, `rounded-e-`) for RTL parity.
- For spring corner morphing on pill controls, use exact half-height radii (e.g. `rounded-[20px]`), not `9999px`.
- Prefer `NwUi.Primitives` for overlays, menus, dialogs, selects, and popovers. Keep zero component JS unless strictly required.
- Verify in Debug with TUnit (`NetWasmBlueprint.Tests`) and Playwright + `axe-core` (`NetWasmBlueprint.BrowserTests`). Keep generated output in `artifacts/`. Do not publish or start CI unless requested.
