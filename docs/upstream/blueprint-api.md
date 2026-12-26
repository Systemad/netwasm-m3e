# Blueprint v4 API review

[Index](https://blazorblueprintui.com/llms/index.txt) dated 2026-12-17, retrieved 2026-12-25. All 167 component and 39 primitive reference files linked by the index. These are documentation pages, not family counts. Cross-check the [source ledger](README.md) before porting. The live pages can change independently of the pinned commit.

## Component parameters

Count each exact parameter name once per component page, across root and parts. Only Parameter tables count. Exclude service properties, methods, examples and primitive pages.

| Parameter | Pages out of 167 |
| --- | ---: |
| Class | 164 |
| AdditionalAttributes | 161 |
| ChildContent | 97 |
| Disabled | 86 |
| Value | 73 |
| AriaLabel | 73 |
| ValueChanged | 58 |
| Required | 45 |
| Name | 42 |
| Label | 41 |
| Placeholder | 39 |
| Orientation | 38 |
| Size | 27 |
| IsLoading | 25 |
| Variant | 22 |
| Icon | 18 |
| OnClick | 17 |
| Color | 16 |
| AsChild | 15 |
| Loading | 5 |
| Radius | 1 |
| Shadow | 0 |
| Elevation | 0 |
| FullWidth | 0 |

## API parity decisions for review

- Map Size and Variant to the closest Kit conventions. [Button](https://blazorblueprintui.com/llms/components/button.txt) uses Small, Default, Large, Icon, IconSmall and IconLarge. [BbThemeScope](https://blazorblueprintui.com/llms/components/theme.txt) uses nullable numeric rem units. Keep shadow and width in Class unless the specific family exposes them.
- [Patterns](https://blazorblueprintui.com/llms/patterns.txt) and [services](https://blazorblueprintui.com/llms/services.txt) supplement the tables. Preserve the actual owning part, names, payloads, defaults, binding pairs, cancellability, callback order and public methods. Check implementation for awaited versus synchronous dispatch.
- 132 component pages declare EventCallback parameters. Nine declare Task-bearing parameters and two declare Action parameters. These sets can overlap. EventCallback itself supports asynchronous handlers. Do not equate it with Action.
- [Button source](https://github.com/blazorblueprintui/ui/blob/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src/BlazorBlueprint.Components/Components/Button/BbButton.razor.cs) awaits OnClick after trigger handling. Kit forwards native events. Document any required async behavior separately.
- Distinguish notification callbacks from result-returning loaders, commands and imperative methods. Preserve cancellation tokens where present. Do not assume an Async suffix or add a second callback solely because work can be asynchronous.

## Page index

Each link opens the original reference with per-part types and defaults. Columns list selected visual parameters, EventCallback names, explicit Task or Action parameters, and methods in Method tables. Names deduplicated across parts. A dash means no matching table row. Prose-only methods and service APIs require separate review.

### Components

| Reference | Visual parameters | EventCallback | Task or Action | Methods |
| --- | --- | --- | --- | --- |
| [accordion](https://blazorblueprintui.com/llms/components/accordion.txt) | Icon | OnValueChange, ValueChanged | - | - |
| [alert-dialog](https://blazorblueprintui.com/llms/components/alert-dialog.txt) | - | OnOpenChange, OpenChanged | - | - |
| [alert](https://blazorblueprintui.com/llms/components/alert.txt) | Icon, Variant | OnDismiss | - | - |
| [app-bar](https://blazorblueprintui.com/llms/components/app-bar.txt) | - | OnBack | - | - |
| [area-chart](https://blazorblueprintui.com/llms/components/area-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [aspect-ratio](https://blazorblueprintui.com/llms/components/aspect-ratio.txt) | - | - | - | - |
| [attachment](https://blazorblueprintui.com/llms/components/attachment.txt) | Orientation, Size, Variant | - | - | - |
| [avatar](https://blazorblueprintui.com/llms/components/avatar.txt) | Size | - | - | - |
| [badge](https://blazorblueprintui.com/llms/components/badge.txt) | Variant | - | - | - |
| [bar-chart](https://blazorblueprintui.com/llms/components/bar-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [barcode](https://blazorblueprintui.com/llms/components/barcode.txt) | Height | OnEncoded | - | GetSvg |
| [bottom-nav](https://blazorblueprintui.com/llms/components/bottom-nav.txt) | Icon | OnClick, ValueChanged | - | - |
| [breadcrumb](https://blazorblueprintui.com/llms/components/breadcrumb.txt) | - | - | - | - |
| [bubble](https://blazorblueprintui.com/llms/components/bubble.txt) | Variant | - | - | - |
| [button-group](https://blazorblueprintui.com/llms/components/button-group.txt) | Orientation | - | - | - |
| [button](https://blazorblueprintui.com/llms/components/button.txt) | Icon, Loading, Size, Variant | OnClick | - | - |
| [calendar](https://blazorblueprintui.com/llms/components/calendar.txt) | - | OnSelect, SelectedChanged | - | - |
| [candlestick-chart](https://blazorblueprintui.com/llms/components/candlestick-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [card](https://blazorblueprintui.com/llms/components/card.txt) | - | - | - | - |
| [carousel](https://blazorblueprintui.com/llms/components/carousel.txt) | Orientation | ActiveIndexChanged, OnSlideChanged, PausedChanged | - | - |
| [cascader](https://blazorblueprintui.com/llms/components/cascader.txt) | - | ValueChanged | - | - |
| [chart-container](https://blazorblueprintui.com/llms/components/chart-container.txt) | - | - | - | - |
| [chart](https://blazorblueprintui.com/llms/components/chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [checkbox-group](https://blazorblueprintui.com/llms/components/checkbox-group.txt) | - | ValuesChanged | - | - |
| [checkbox](https://blazorblueprintui.com/llms/components/checkbox.txt) | - | CheckedChanged, IndeterminateChanged | - | - |
| [chip](https://blazorblueprintui.com/llms/components/chip.txt) | Icon, Size, Variant | OnClick, OnDismiss, SelectedChanged, ValueChanged, ValuesChanged | - | - |
| [collapsible](https://blazorblueprintui.com/llms/components/collapsible.txt) | - | OpenChanged | - | - |
| [color-picker](https://blazorblueprintui.com/llms/components/color-picker.txt) | - | ValueChanged | - | - |
| [combobox](https://blazorblueprintui.com/llms/components/combobox.txt) | IsLoading | OnLoadMore, SearchQueryChanged, ValueChanged | - | - |
| [command](https://blazorblueprintui.com/llms/components/command.txt) | Icon, IsLoading | OnLoadMore, OnSelect, OnValueChange, OpenChanged, SearchQueryChanged | - | FocusAsync |
| [context-menu](https://blazorblueprintui.com/llms/components/context-menu.txt) | Icon | CheckedChanged, OnClick, OpenChanged, ValueChanged | - | - |
| [copy-text](https://blazorblueprintui.com/llms/components/copy-text.txt) | - | OnCopied, OnCopyFailed | ValueFuncAsync | - |
| [currency-input](https://blazorblueprintui.com/llms/components/currency-input.txt) | - | ValueChanged | - | - |
| [dashboard-grid](https://blazorblueprintui.com/llms/components/dashboard-grid.txt) | Loading | OnAddWidget, OnRemove, StateChanged | - | - |
| [data-grid](https://blazorblueprintui.com/llms/components/data-grid.txt) | IsLoading, Width | ExpandedNodesChanged, OnApply, OnBatchCancel, OnBatchCommit, OnClear, OnCollapseAll, OnColumnReorder, OnColumnResize, OnExpandAll, OnExport, OnFilter, OnGroupCollapse, OnGroupExpand, OnNodeCollapse, OnNodeExpand, OnRowCancel, OnRowClick, OnRowCollapse, OnRowCommit, OnRowExpand, OnSort, SearchTextChanged, SelectedItemsChanged, StateChanged | LoadChildren, LoadChildrenPaged | - |
| [data-matrix](https://blazorblueprintui.com/llms/components/data-matrix.txt) | Size | OnEncoded | - | GetSvg |
| [data-table](https://blazorblueprintui.com/llms/components/data-table.txt) | IsLoading, Width | OnFilter, OnGlobalSearchChanged, OnSort, SelectedItemsChanged | OnColumnVisibilityChanged, PreprocessData | - |
| [data-view](https://blazorblueprintui.com/llms/components/data-view.txt) | IsLoading | OnFilter, OnSort, SelectedItemsChanged | PreprocessData | - |
| [date-input](https://blazorblueprintui.com/llms/components/date-input.txt) | - | ValueChanged | - | - |
| [date-picker](https://blazorblueprintui.com/llms/components/date-picker.txt) | - | OnCommit, ValueChanged | - | - |
| [date-range-picker](https://blazorblueprintui.com/llms/components/date-range-picker.txt) | - | ValueChanged | - | Clear, Contains, Create, Custom, FromPreset |
| [date-time-picker](https://blazorblueprintui.com/llms/components/date-time-picker.txt) | - | ValueChanged | - | - |
| [dialog](https://blazorblueprintui.com/llms/components/dialog.txt) | - | OnClick, OnEscapeKeyDown, OnOpenChange, OpenChanged | - | - |
| [dock](https://blazorblueprintui.com/llms/components/dock.txt) | Icon | OnLayoutChanged, OnPanelClosed | - | - |
| [drawer](https://blazorblueprintui.com/llms/components/drawer.txt) | Icon | OnClick, OpenChanged, SnapIndexChanged | - | - |
| [dropdown-menu](https://blazorblueprintui.com/llms/components/dropdown-menu.txt) | Icon | CheckedChanged, OnClick, OnClickOutside, OnEscapeKeyDown, OnOpenChange, OpenChanged, ValueChanged | - | - |
| [dynamic-form](https://blazorblueprintui.com/llms/components/dynamic-form.txt) | - | OnFieldChanged, OnSubmit, OnValidSubmit, ValuesChanged | - | - |
| [empty](https://blazorblueprintui.com/llms/components/empty.txt) | Icon, Size | - | - | - |
| [event-calendar](https://blazorblueprintui.com/llms/components/event-calendar.txt) | - | CurrentDateChanged, OnDateClick, OnEventClick, OnViewRangeChanged, ViewChanged | - | - |
| [exit-prompt](https://blazorblueprintui.com/llms/components/exit-prompt.txt) | - | OnLeft, OnPrompted, OnStayed | - | - |
| [fab](https://blazorblueprintui.com/llms/components/fab.txt) | Icon, Size, Variant | OnClick | - | - |
| [field](https://blazorblueprintui.com/llms/components/field.txt) | Orientation, Variant | - | - | - |
| [file-upload](https://blazorblueprintui.com/llms/components/file-upload.txt) | - | FilesChanged, OnUploadFinished, OnValidationError | UploadHandler | CancelUpload, ClearFiles, UploadFileAsync, UploadFilesAsync |
| [filter-builder](https://blazorblueprintui.com/llms/components/filter-builder.txt) | - | FilterChanged, OnChanged, OnFilterChanged, OnRemove | - | ApplyPresetAsync |
| [form-field-cascader](https://blazorblueprintui.com/llms/components/form-field-cascader.txt) | Orientation | ValueChanged | - | - |
| [form-field-checkbox-group](https://blazorblueprintui.com/llms/components/form-field-checkbox-group.txt) | Orientation | ValuesChanged | - | - |
| [form-field-checkbox](https://blazorblueprintui.com/llms/components/form-field-checkbox.txt) | Orientation | CheckedChanged, IndeterminateChanged | - | - |
| [form-field-combobox](https://blazorblueprintui.com/llms/components/form-field-combobox.txt) | IsLoading, Orientation | OnLoadMore, SearchQueryChanged, ValueChanged | - | - |
| [form-field-currency-input](https://blazorblueprintui.com/llms/components/form-field-currency-input.txt) | Orientation | ValueChanged | - | - |
| [form-field-date-input](https://blazorblueprintui.com/llms/components/form-field-date-input.txt) | Orientation | ValueChanged | - | - |
| [form-field-date-picker](https://blazorblueprintui.com/llms/components/form-field-date-picker.txt) | Orientation | ValueChanged | - | - |
| [form-field-date-range-picker](https://blazorblueprintui.com/llms/components/form-field-date-range-picker.txt) | Orientation | ValueChanged | - | Contains, Create, Custom, FromPreset |
| [form-field-date-time-picker](https://blazorblueprintui.com/llms/components/form-field-date-time-picker.txt) | Orientation | ValueChanged | - | - |
| [form-field-file-upload](https://blazorblueprintui.com/llms/components/form-field-file-upload.txt) | Orientation | FilesChanged, OnValidationError | - | ClearFiles |
| [form-field-input-otp](https://blazorblueprintui.com/llms/components/form-field-input-otp.txt) | Orientation, Size | OnComplete, ValueChanged | - | - |
| [form-field-input](https://blazorblueprintui.com/llms/components/form-field-input.txt) | Orientation | OnErrorCleared, OnParseError, ValueChanged | - | - |
| [form-field-masked-input](https://blazorblueprintui.com/llms/components/form-field-masked-input.txt) | Orientation | ValueChanged | - | - |
| [form-field-month-picker](https://blazorblueprintui.com/llms/components/form-field-month-picker.txt) | Orientation | ValueChanged | - | - |
| [form-field-multi-select](https://blazorblueprintui.com/llms/components/form-field-multi-select.txt) | IsLoading, Orientation | OnLoadMore, SearchQueryChanged, ValuesChanged | - | - |
| [form-field-native-select](https://blazorblueprintui.com/llms/components/form-field-native-select.txt) | Orientation, Size | ValueChanged | - | - |
| [form-field-numeric-input](https://blazorblueprintui.com/llms/components/form-field-numeric-input.txt) | Orientation | ValueChanged | - | - |
| [form-field-quantity-stepper](https://blazorblueprintui.com/llms/components/form-field-quantity-stepper.txt) | Orientation | OnRemove, ValueChanged | - | - |
| [form-field-radio-group](https://blazorblueprintui.com/llms/components/form-field-radio-group.txt) | Orientation | ValueChanged | - | - |
| [form-field-select](https://blazorblueprintui.com/llms/components/form-field-select.txt) | IsLoading, Orientation | OnLoadMore, ValueChanged | - | - |
| [form-field-switch](https://blazorblueprintui.com/llms/components/form-field-switch.txt) | Orientation, Size | CheckedChanged | - | - |
| [form-field-tag-input](https://blazorblueprintui.com/llms/components/form-field-tag-input.txt) | Orientation, Variant | OnTagRejected, TagsChanged | OnSearchSuggestions | - |
| [form-field-textarea](https://blazorblueprintui.com/llms/components/form-field-textarea.txt) | Orientation | ValueChanged | - | - |
| [form-field-time-input](https://blazorblueprintui.com/llms/components/form-field-time-input.txt) | Orientation | ValueChanged | - | - |
| [form-field-time-picker](https://blazorblueprintui.com/llms/components/form-field-time-picker.txt) | Orientation | ValueChanged | - | - |
| [form-field-tree-select](https://blazorblueprintui.com/llms/components/form-field-tree-select.txt) | Orientation | ValueChanged, ValuesChanged | - | - |
| [form-section](https://blazorblueprintui.com/llms/components/form-section.txt) | - | - | - | - |
| [form-wizard](https://blazorblueprintui.com/llms/components/form-wizard.txt) | Icon | CurrentStepChanged, OnComplete, OnStepChanged | - | - |
| [funnel-chart](https://blazorblueprintui.com/llms/components/funnel-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [gantt](https://blazorblueprintui.com/llms/components/gantt.txt) | Height, Loading, Width | CollapsedIdsChanged, OnBuilt, OnDependencyClick, OnDependencyCreate, OnTaskChange, OnTaskClick, OnTaskMove, ZoomChanged | - | CollapseAllAsync, ExpandAllAsync, GoToTodayAsync, ScrollToAsync, SetZoomAsync |
| [gauge-chart](https://blazorblueprintui.com/llms/components/gauge-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [heatmap-chart](https://blazorblueprintui.com/llms/components/heatmap-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [height-animation](https://blazorblueprintui.com/llms/components/height-animation.txt) | - | - | - | - |
| [highlighter](https://blazorblueprintui.com/llms/components/highlighter.txt) | - | - | - | - |
| [hover-card](https://blazorblueprintui.com/llms/components/hover-card.txt) | - | OnOpenChange, OpenChanged | - | - |
| [image](https://blazorblueprintui.com/llms/components/image.txt) | - | OnError, OnLoad | - | - |
| [input-field](https://blazorblueprintui.com/llms/components/input-field.txt) | - | OnErrorCleared, OnParseError, ValueChanged | - | - |
| [input-group](https://blazorblueprintui.com/llms/components/input-group.txt) | Icon, Size, Variant | OnClick, ValueChanged | OnInputRef | - |
| [input-otp](https://blazorblueprintui.com/llms/components/input-otp.txt) | Size | OnComplete, ValueChanged | - | - |
| [input](https://blazorblueprintui.com/llms/components/input.txt) | - | ValueChanged | - | - |
| [item](https://blazorblueprintui.com/llms/components/item.txt) | Size, Variant | - | - | - |
| [kbd](https://blazorblueprintui.com/llms/components/kbd.txt) | Size | - | - | - |
| [label](https://blazorblueprintui.com/llms/components/label.txt) | - | - | - | - |
| [line-chart](https://blazorblueprintui.com/llms/components/line-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [link](https://blazorblueprintui.com/llms/components/link.txt) | Variant | OnClick | - | - |
| [list-box](https://blazorblueprintui.com/llms/components/list-box.txt) | Height | SearchTextChanged, ValueChanged, ValuesChanged | - | - |
| [map-chart](https://blazorblueprintui.com/llms/components/map-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [markdown-editor](https://blazorblueprintui.com/llms/components/markdown-editor.txt) | - | ValueChanged | - | - |
| [marker](https://blazorblueprintui.com/llms/components/marker.txt) | Variant | - | - | - |
| [masked-input](https://blazorblueprintui.com/llms/components/masked-input.txt) | - | ValueChanged | - | - |
| [menubar](https://blazorblueprintui.com/llms/components/menubar.txt) | - | CheckedChanged, OnClick, ValueChanged | - | - |
| [message](https://blazorblueprintui.com/llms/components/message.txt) | - | - | - | - |
| [month-picker](https://blazorblueprintui.com/llms/components/month-picker.txt) | - | ValueChanged | - | - |
| [motion](https://blazorblueprintui.com/llms/components/motion.txt) | - | - | - | - |
| [multi-select](https://blazorblueprintui.com/llms/components/multi-select.txt) | IsLoading | OnLoadMore, SearchQueryChanged, ValuesChanged | - | CloseAsync |
| [native-select](https://blazorblueprintui.com/llms/components/native-select.txt) | Size | ValueChanged | - | - |
| [navigation-menu](https://blazorblueprintui.com/llms/components/navigation-menu.txt) | - | - | - | - |
| [notification-badge](https://blazorblueprintui.com/llms/components/notification-badge.txt) | Variant | - | - | - |
| [numeric-input](https://blazorblueprintui.com/llms/components/numeric-input.txt) | - | ValueChanged | - | - |
| [page-transition](https://blazorblueprintui.com/llms/components/page-transition.txt) | - | - | - | - |
| [pagination](https://blazorblueprintui.com/llms/components/pagination.txt) | Size | CurrentPageChanged, OnClick, OnPageChanged, OnPageSizeChanged | - | - |
| [pdf-viewer](https://blazorblueprintui.com/llms/components/pdf-viewer.txt) | Height | OnDocumentLoaded, OnPageChanged | - | DownloadAsync, FitToWidthAsync, GetCurrentPageAsync, GetPageCountAsync, GoToPageAsync, LoadDataAsync, NextPageAsync, PreviousPageAsync, SetScaleAsync, ZoomInAsync, ZoomOutAsync |
| [pick-list](https://blazorblueprintui.com/llms/components/pick-list.txt) | Height, Orientation | OnMove, ValuesChanged | - | - |
| [pie-chart](https://blazorblueprintui.com/llms/components/pie-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [pivot-data-grid](https://blazorblueprintui.com/llms/components/pivot-data-grid.txt) | Height, Loading | OnBuilt, OnCellClick | - | - |
| [popover](https://blazorblueprintui.com/llms/components/popover.txt) | - | OnClick, OnClickOutside, OnContentReady, OnEscapeKeyDown, OnOpenChange, OpenChanged | - | - |
| [progress](https://blazorblueprintui.com/llms/components/progress.txt) | - | - | - | - |
| [qr-code](https://blazorblueprintui.com/llms/components/qr-code.txt) | Size | OnEncoded | - | GetSvg |
| [quantity-stepper](https://blazorblueprintui.com/llms/components/quantity-stepper.txt) | - | OnRemove, ValueChanged | - | - |
| [radar-chart](https://blazorblueprintui.com/llms/components/radar-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [radial-bar-chart](https://blazorblueprintui.com/llms/components/radial-bar-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [radio-group](https://blazorblueprintui.com/llms/components/radio-group.txt) | - | ValueChanged | - | - |
| [range-slider](https://blazorblueprintui.com/llms/components/range-slider.txt) | Orientation | ValueChanged | - | - |
| [rating](https://blazorblueprintui.com/llms/components/rating.txt) | Icon, Size | ValueChanged | - | - |
| [render-state-provider](https://blazorblueprintui.com/llms/components/render-state-provider.txt) | - | - | - | - |
| [resizable](https://blazorblueprintui.com/llms/components/resizable.txt) | - | OnResizeEnd | - | - |
| [responsive-nav](https://blazorblueprintui.com/llms/components/responsive-nav.txt) | - | OnClick | - | - |
| [rich-text-editor](https://blazorblueprintui.com/llms/components/rich-text-editor.txt) | Height | DeltaValueChanged, OnBlur, OnFocus, OnSelectionChange, OnTextChange, ValueChanged | ImageUploader | - |
| [rose-chart](https://blazorblueprintui.com/llms/components/rose-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [sankey-chart](https://blazorblueprintui.com/llms/components/sankey-chart.txt) | Color, Height, IsLoading, Orientation, Width | OnChartClick, OnDataPointClick | - | - |
| [scatter-chart](https://blazorblueprintui.com/llms/components/scatter-chart.txt) | Color, Height, IsLoading, Width | OnChartClick, OnDataPointClick | - | - |
| [scheduler](https://blazorblueprintui.com/llms/components/scheduler.txt) | - | DateChanged, EventsChanged, FirstDayOfWeekChanged, OnEventChange, ViewChanged, VisibleResourceIdsChanged | - | ApplyChange, Clone, CommitInteractionAsync, CopyTo, CreateEvent, EditEvent, Expand, ToInstant, Validate |
| [screen-transition](https://blazorblueprintui.com/llms/components/screen-transition.txt) | - | - | - | - |
| [scroll-area](https://blazorblueprintui.com/llms/components/scroll-area.txt) | Height, Orientation | - | - | - |
| [scroll-to-top](https://blazorblueprintui.com/llms/components/scroll-to-top.txt) | Size, Variant | OnScrolledToTop | - | - |
| [section-header](https://blazorblueprintui.com/llms/components/section-header.txt) | - | - | - | - |
| [select](https://blazorblueprintui.com/llms/components/select.txt) | IsLoading | OnLoadMore, OpenChanged, ValueChanged | - | - |
| [selection-indicator](https://blazorblueprintui.com/llms/components/selection-indicator.txt) | - | - | - | - |
| [separator](https://blazorblueprintui.com/llms/components/separator.txt) | Orientation | - | - | - |
| [sheet](https://blazorblueprintui.com/llms/components/sheet.txt) | - | OnClick, OnEscapeKeyDown, OnOpenChange, OpenChanged | - | - |
| [sidebar](https://blazorblueprintui.com/llms/components/sidebar.txt) | Size, Variant | OnClick, OpenChanged, OpenMobileChanged | - | - |
| [signature](https://blazorblueprintui.com/llms/components/signature.txt) | Height | ValueChanged | - | ClearAsync, GetPngAsync, GetPngBytesAsync, GetStrokesAsync, SetStrokesAsync |
| [skeleton](https://blazorblueprintui.com/llms/components/skeleton.txt) | Height, Width | - | - | - |
| [slider](https://blazorblueprintui.com/llms/components/slider.txt) | Orientation | ValueChanged | - | - |
| [sortable](https://blazorblueprintui.com/llms/components/sortable.txt) | - | OnAdd, OnRemove, OnUpdate | - | - |
| [spinner](https://blazorblueprintui.com/llms/components/spinner.txt) | Size | - | - | - |
| [split-button](https://blazorblueprintui.com/llms/components/split-button.txt) | Icon, Size, Variant | OnClick | - | - |
| [stepper](https://blazorblueprintui.com/llms/components/stepper.txt) | Icon, Orientation | ActiveStepChanged | - | - |
| [switch](https://blazorblueprintui.com/llms/components/switch.txt) | Size | CheckedChanged | - | - |
| [tabs](https://blazorblueprintui.com/llms/components/tabs.txt) | Orientation | OnValueChange, ValueChanged | - | - |
| [tag-input](https://blazorblueprintui.com/llms/components/tag-input.txt) | Variant | OnTagRejected, TagsChanged | OnSearchSuggestions | - |
| [textarea](https://blazorblueprintui.com/llms/components/textarea.txt) | - | ValueChanged | - | - |
| [theme](https://blazorblueprintui.com/llms/components/theme.txt) | Radius, Size, Variant | - | - | DisposeAsync, InitializeAsync, SetBaseColorAsync, SetDarkModeAsync, SetDesignAsync, SetPresetAsync, SetPrimaryColorAsync, SetRadiusAsync, ToggleDarkModeAsync |
| [time-input](https://blazorblueprintui.com/llms/components/time-input.txt) | - | ValueChanged | - | - |
| [time-picker](https://blazorblueprintui.com/llms/components/time-picker.txt) | - | ValueChanged | - | - |
| [timeline](https://blazorblueprintui.com/llms/components/timeline.txt) | Color, Loading, Size, Variant | - | - | - |
| [toast](https://blazorblueprintui.com/llms/components/toast.txt) | - | OnDismiss, OnHold, OnPause, OnResume | - | - |
| [toggle-group](https://blazorblueprintui.com/llms/components/toggle-group.txt) | Size, Variant | ValueChanged, ValuesChanged | - | - |
| [toggle](https://blazorblueprintui.com/llms/components/toggle.txt) | Size, Variant | PressedChanged | - | - |
| [tooltip](https://blazorblueprintui.com/llms/components/tooltip.txt) | - | OnMouseEnter, OnMouseLeave, OpenChanged | - | - |
| [tree-select](https://blazorblueprintui.com/llms/components/tree-select.txt) | - | ValueChanged, ValuesChanged | - | - |
| [tree-view](https://blazorblueprintui.com/llms/components/tree-view.txt) | Icon | CheckedValuesChanged, ExpandedValuesChanged, OnCheckedChanged, OnNodeClick, OnNodeCollapse, OnNodeDrop, OnNodeExpand, OnSearch, SearchTextChanged, SelectedValueChanged, SelectedValuesChanged | OnLoadChildren | - |
| [typography](https://blazorblueprintui.com/llms/components/typography.txt) | - | - | - | - |

### Primitives

| Reference | Visual parameters | EventCallback | Task or Action | Methods |
| --- | --- | --- | --- | --- |
| [accordion](https://blazorblueprintui.com/llms/primitives/accordion.txt) | - | OnValueChange, ValueChanged | - | - |
| [alert-dialog](https://blazorblueprintui.com/llms/primitives/alert-dialog.txt) | - | OnOpenChange, OpenChanged | - | - |
| [barcode](https://blazorblueprintui.com/llms/primitives/barcode.txt) | - | - | - | DescribeInput, Encode |
| [checkbox](https://blazorblueprintui.com/llms/primitives/checkbox.txt) | Size | CheckedChanged, IndeterminateChanged | - | - |
| [collapsible](https://blazorblueprintui.com/llms/primitives/collapsible.txt) | - | OpenChanged | - | - |
| [context-menu](https://blazorblueprintui.com/llms/primitives/context-menu.txt) | - | CheckedChanged, OnClick, OpenChanged | - | - |
| [dashboard-grid](https://blazorblueprintui.com/llms/primitives/dashboard-grid.txt) | - | - | - | - |
| [data-grid](https://blazorblueprintui.com/llms/primitives/data-grid.txt) | - | OnColumnReorder, OnColumnResize, OnColumnVisibilityChange, OnPageChange, OnPageSizeChange, OnRowClick, OnRowContextMenu, OnRowSelect, OnSelectionChange, OnSortChange, OnToggleExpand, StateChanged | OnCancelEdit, OnCommitEdit | - |
| [data-matrix](https://blazorblueprintui.com/llms/primitives/data-matrix.txt) | - | - | - | Encode |
| [dialog](https://blazorblueprintui.com/llms/primitives/dialog.txt) | - | OnClick, OnEscapeKeyDown, OnOpenChange, OpenChanged | EnterAnimation, ExitAnimation | - |
| [direction](https://blazorblueprintui.com/llms/primitives/direction.txt) | - | - | - | Resolve |
| [dropdown-menu](https://blazorblueprintui.com/llms/primitives/dropdown-menu.txt) | - | CheckedChanged, OnClick, OnClickOutside, OnEscapeKeyDown, OnOpenChange, OpenChanged | - | - |
| [filtering](https://blazorblueprintui.com/llms/primitives/filtering.txt) | - | - | - | Clone, FromJson, GetOperatorLabel, GetOperatorOptions, GetOperatorsForType, IsDatePresetOperator, IsRangeOperator, IsValuelessOperator, MatchesValue, ToExpression<T>, ToExpressionForSelector<T>, ToFunc<T>, ToJson |
| [floating-portal](https://blazorblueprintui.com/llms/primitives/floating-portal.txt) | - | OnDismiss, OnPlacementChanged, OnReady | - | - |
| [gantt](https://blazorblueprintui.com/llms/primitives/gantt.txt) | - | - | - | At, Build, Build<TItem>, Position |
| [hover-card](https://blazorblueprintui.com/llms/primitives/hover-card.txt) | - | OnOpenChange, OpenChanged | - | - |
| [label](https://blazorblueprintui.com/llms/primitives/label.txt) | - | - | - | - |
| [menu](https://blazorblueprintui.com/llms/primitives/menu.txt) | - | ValueChanged | - | - |
| [menubar](https://blazorblueprintui.com/llms/primitives/menubar.txt) | - | CheckedChanged, OnClick | - | - |
| [navigation-menu](https://blazorblueprintui.com/llms/primitives/navigation-menu.txt) | - | - | - | - |
| [pivot](https://blazorblueprintui.com/llms/primitives/pivot.txt) | - | - | - | Build<TItem>, GetItems, GetValue, Path |
| [popover](https://blazorblueprintui.com/llms/primitives/popover.txt) | - | OnClick, OnClickOutside, OnContentReady, OnEscapeKeyDown, OnOpenChange, OpenChanged | - | - |
| [progress](https://blazorblueprintui.com/llms/primitives/progress.txt) | - | - | - | - |
| [qr-code](https://blazorblueprintui.com/llms/primitives/qr-code.txt) | - | - | - | Encode, GetCapacity |
| [radio-group](https://blazorblueprintui.com/llms/primitives/radio-group.txt) | - | ValueChanged | - | - |
| [scroll-area](https://blazorblueprintui.com/llms/primitives/scroll-area.txt) | Orientation | - | - | - |
| [select](https://blazorblueprintui.com/llms/primitives/select.txt) | - | OnValueChange, OpenChanged, ValueChanged | - | - |
| [separator](https://blazorblueprintui.com/llms/primitives/separator.txt) | Orientation | - | - | - |
| [sheet](https://blazorblueprintui.com/llms/primitives/sheet.txt) | - | OnClick, OnEscapeKeyDown, OnOpenChange, OpenChanged | - | - |
| [signature-pad](https://blazorblueprintui.com/llms/primitives/signature-pad.txt) | - | OnChange | - | ClearAsync, GetPngAsync, GetPngBytesAsync, GetStrokesAsync, GetSvgAsync, IsEmptyAsync, SetStrokesAsync, UndoAsync |
| [slider](https://blazorblueprintui.com/llms/primitives/slider.txt) | Orientation | ValueChanged | - | - |
| [sortable](https://blazorblueprintui.com/llms/primitives/sortable.txt) | - | OnAdd, OnRemove, OnUpdate | - | - |
| [swipe-area](https://blazorblueprintui.com/llms/primitives/swipe-area.txt) | - | OnSwipe, OnSwipeCancel, OnSwipeMove | TouchAction | CancelAsync |
| [switch](https://blazorblueprintui.com/llms/primitives/switch.txt) | - | CheckedChanged | - | - |
| [table](https://blazorblueprintui.com/llms/primitives/table.txt) | - | OnPageChange, OnPageSizeChange, OnRowSelect, OnSelectionChange, OnSortChange, StateChanged | - | - |
| [tabs](https://blazorblueprintui.com/llms/primitives/tabs.txt) | Orientation | OnValueChange, ValueChanged | - | - |
| [toggle](https://blazorblueprintui.com/llms/primitives/toggle.txt) | Orientation | PressedChanged, ValueChanged, ValuesChanged | - | - |
| [tooltip](https://blazorblueprintui.com/llms/primitives/tooltip.txt) | - | OnMouseEnter, OnMouseLeave, OpenChanged | - | - |
| [tree-view](https://blazorblueprintui.com/llms/primitives/tree-view.txt) | - | CheckedValuesChanged, ExpandedValuesChanged, OnNodeClick, OnNodeCollapse, OnNodeExpand, SelectedValueChanged, SelectedValuesChanged | - | - |
