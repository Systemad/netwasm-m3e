# M3 Expressive Porting Guidelines

1. Check exact M3E geometry, color roles, and spring tokens in `google-m3-expressive-design-skill` and `matraic/m3e`.
2. Wrap `NwUi.Primitives` for overlays, dialogs, menus, selects, and popovers; write pure `.nwui`/`.cs` for everything else.
3. Place component under `src/Components/Md<Name>/` with `component.json` (`name` lowercase, `title` exact folder name).
4. Use `--m3-*` tokens (`src/Styles/m3.css`) and CSS logical properties only. Use exact half-height radii for morphing pill shapes.
5. Add Docs page in `samples/NetWasmBlueprint.Docs/Pages/`, unit tests in `M3ComponentsTests.cs`, and route in `AccessibilityTests.cs`.
