# M3 Expressive Component Roadmap

Tracks Material Design 3 Expressive components in this library (44 implemented).
Design specs: [google-m3-expressive-design-skill](https://github.com/abhixv/google-m3-expressive-design-skill) & [matraic/m3e](https://github.com/matraic/m3e).
Built on `NwUi` / `NwUi.Primitives` (`0.24.0`) and `NetWasm.UI.Kit` (`0.4.0`).

---

## Done (8)

- [x] `MdTheme` — Pure C# OKLCH dynamic theme engine (9 variants, 3 contrast levels, hex seed)
- [x] `MdButton` — 5 variants, 5 sizes, half-height pill press morph, toggle morph
- [x] `MdButtonGroup` — `connected` & `standard` expressive groups
- [x] `MdSwitch` — 52×32 track, 16/24/28dp spring handle, `none` / `selected` / `both` icons
- [x] `MdCard` — `elevated`, `filled`, `outlined` surface-container tiers
- [x] `MdTabs` — `primary` (pill indicator) & `secondary` (full-width indicator)
- [x] `MdBadge` — 6dp dot & 16dp count/label pill
- [x] `MdChip` — `assist`, `filter`, `input`, `suggestion`, optional `Elevated`

---

## Batch A — Tier 1 Basic (Done — 13)

- [x] `MdIconButton` — standard / filled / tonal / outlined + toggle pill ↔ square morph
- [x] `MdFab` — small / standard / large / extended FAB (`primary-container`, `secondary`, `tertiary`)
- [x] `MdDivider` — horizontal / vertical / inset (`outline-variant`)
- [x] `MdList` (`MdListItem`) — 1/2/3-line items, leading/trailing slots, state layers
- [x] `MdCheckbox` — checked / unchecked / indeterminate / error + 40dp state layer
- [x] `MdRadioGroup` (`MdRadio`) — spring dot scale + 40dp state layer
- [x] `MdTextField` — M3 filled & outlined text field, label, supporting/error text
- [x] `MdSlider` — M3E active/inactive track with gap, stop dot, vertical handle bar
- [x] `MdProgress` — linear & circular with M3E animated **wavy** variant, track gap & stop dot
- [x] `MdLoadingIndicator` — M3E morphing shape loader (contained & uncontained)
- [x] `MdAvatar` — M3 tonal containers (`primary`, `secondary`, `tertiary`) + image fallback
- [x] `MdSkeleton` — `surface-container-highest` shimmer
- [x] `MdTypography` — M3 30-style baseline + emphasized type scale

---

## Batch B — Tier 2 App Shell, Navigation & Core Overlays (Done — 9)

- [x] `MdTopAppBar` — small, center-aligned, medium, large; scrolled surface-container tone
- [x] `MdNavigationBar` — mobile bottom bar with active indicator pill & badge support
- [x] `MdNavigationRail` — desktop/tablet rail (collapsed & expanded) with FAB slot
- [x] `MdNavigationDrawer` — modal drawer (`NwUi.Primitives` `Dialog`)
- [x] `MdAppShell` — adaptive layout composing `MdTopAppBar` + `MdNavigationRail` + `MdNavigationBar`
- [x] `MdToolbar` — M3E floating & docked toolbars
- [x] `MdDialog` — `rounded-m3-xl` (28dp), `surface-container-high` (`NwUi.Primitives` `Dialog`)
- [x] `MdBottomSheet` — `rounded-t-m3-xl`, drag handle (`NwUi.Primitives` `Dialog` / Kit `Sheet`)
- [x] `MdSnackbar` — inverse-surface snackbar with action & close

---

## Batch C — Tier 2 Overlays & Menus (Done — 6)

- [x] `MdMenu` — standard & vibrant M3 menu (`NwUi.Primitives` `Menu`)
- [x] `MdSelect` — filled & outlined M3 select (`NwUi.Primitives` `Select`)
- [x] `MdSplitButton` — M3E split action + chevron menu trigger (`NwUi.Primitives` `Menu`)
- [x] `MdTooltip` — plain & rich M3 tooltips (`NwUi.Primitives` `Tooltip`)
- [x] `MdAccordion` — M3E separated cards morphing corners on expand (`NwUi.Primitives` `Accordion`)
- [x] `MdSearchBar` — full-pill search bar + filterable view (`NwUi.Primitives` `Command`)
- [x] `MdHoverCard` — rich hover preview card (`NwUi.Primitives` `Tooltip`)
- [-] `MdFabMenu` — *Not planned for now*

---

## Batch D — Tier 3 Data, Layout & Dates *(7 done, 3 deferred)*

- [x] `MdTable` — basic composable M3E table (also powers Docs `ApiTable`)
- [x] `MdDataTable` — typed sortable, filterable, paginated data table
- [x] `MdPaginator` — item range readout & RTL-aware first/prev/next/last controls
- [x] `MdGrid` (`MdGridItem`) — typed responsive CSS grid & column/row span wrapper
- [x] `MdSurface` — M3 tonal surface container (`surface`..`highest`, elevations, `Expand`)
- [-] `MdCalendar` — deferred
- [-] `MdDatePicker` — deferred
- [-] `MdCombobox` — deferred
- [x] `MdStepper` — horizontal & vertical M3 stepper with step states & panels
- [x] `MdCarousel` — M3E dynamic-width multi-browse, hero & paged carousel
