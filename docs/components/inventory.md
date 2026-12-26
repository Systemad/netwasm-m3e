# Component inventory

[Blueprint 8e6d647c9b3a3d0edf10a453e9b81a503ef70253](https://github.com/blazorblueprintui/ui/tree/8e6d647c9b3a3d0edf10a453e9b81a503ef70253/src)

**33 local registry entries (27 styled Blueprint families, one Table primitive and five native additions). All remain candidates.** Of 144 styled Blueprint families, 26 have an exact case-insensitive Kit v0.2.0 catalog match. A match does not establish feature parity. Direction, DropZone and Form are additional Kit entries. Primitive and extension rows track Blueprint source separately.

[Kit catalog](https://github.com/matengo/NetWasm.UI.Kit/tree/v0.2.0/src/NwUi.Kit/Components) | [Family review](../porting-guidelines/README.md)

## Components

| Blueprint family | Kit name match | Local registry | Blueprint parts |
| --- | --- | --- | --- |
| Accordion | accordion | - | BbAccordion, BbAccordionContent, BbAccordionItem, BbAccordionTrigger |
| Alert | alert | - | BbAlert, BbAlertDescription, BbAlertTitle |
| AlertDialog | alertdialog | - | BbAlertDialog, BbAlertDialogAction, BbAlertDialogCancel, BbAlertDialogContent, BbAlertDialogDescription, BbAlertDialogFooter, BbAlertDialogHeader, BbAlertDialogTitle, BbAlertDialogTrigger |
| AppBar | - | [`@blueprint/appbar`](app-bar.md) (candidate) | BbAppBar |
| AspectRatio | - | [`@blueprint/aspectratio`](aspect-ratio.md) (candidate) | BbAspectRatio |
| Attachment | - | - | BbAttachment, BbAttachmentAction, BbAttachmentActions, BbAttachmentContent, BbAttachmentDescription, BbAttachmentGroup, BbAttachmentMedia, BbAttachmentTitle, BbAttachmentTrigger |
| Avatar | - | [`@blueprint/avatar`](avatar.md) (candidate) | BbAvatar, BbAvatarFallback, BbAvatarGroup, BbAvatarImage |
| Badge | badge | - | BbBadge, BbBadgeIcon |
| Barcode | - | - | BbBarcode |
| BottomNav | - | [`@blueprint/bottomnav`](bottom-nav.md) (candidate) | BbBottomNav, BbBottomNavItem |
| Breadcrumb | - | [`@blueprint/breadcrumb`](breadcrumb.md) (candidate) | BbBreadcrumb, BbBreadcrumbEllipsis, BbBreadcrumbItem, BbBreadcrumbLink, BbBreadcrumbList, BbBreadcrumbPage, BbBreadcrumbSeparator |
| Bubble | - | - | BbBubble, BbBubbleContent, BbBubbleGroup, BbBubbleReactions |
| Button | button | - | BbButton |
| ButtonGroup | - | [`@blueprint/buttongroup`](button-group.md) (candidate) | BbButtonGroup, BbButtonGroupSeparator, BbButtonGroupText |
| Calendar | - | - | BbCalendar |
| Card | card | - | BbCard, BbCardAction, BbCardContent, BbCardDescription, BbCardFooter, BbCardHeader, BbCardTitle |
| Carousel | - | - | BbCarousel, BbCarouselContent, BbCarouselItem, BbCarouselNext, BbCarouselPrevious |
| Cascader | - | - | BbCascader |
| Chart | chart | - | BbArea, BbAreaChart, BbBar, BbBarChart, BbCandlestick, BbCandlestickChart, BbCenterLabel, BbChart, BbChartBase, BbChartContainer, BbChartLegend, BbChartTooltip, BbFill, BbFunnel, BbFunnelChart, BbGauge, BbGaugeChart, BbGradientStop, BbGrid, BbHeatmap, BbHeatmapChart, BbLine, BbLineChart, BbLinearGradient, BbMap, BbMap, BbMapChart, BbPie, BbPieChart, BbRadar, BbRadarChart, BbRadialBar, BbRadialBarChart, BbReferenceLine, BbRose, BbRoseChart, BbSankey, BbSankeyChart, BbScatter, BbScatterChart, BbVisualMap, BbXAxis, BbYAxis |
| Checkbox | checkbox | - | BbCheckbox |
| CheckboxGroup | - | - | BbCheckboxGroup, BbCheckboxGroupItem |
| Chip | - | [`@blueprint/chip`](chip.md) (candidate) | BbChip, BbChipSet |
| Collapsible | collapsible | - | BbCollapsible, BbCollapsibleContent, BbCollapsibleTrigger |
| ColorPicker | - | - | BbColorPicker |
| Combobox | combobox | - | BbCombobox, BbComboboxGroup, BbComboboxItem |
| Command | command | - | BbCommand, BbCommandDialog, BbCommandEmpty, BbCommandGroup, BbCommandInput, BbCommandItem, BbCommandList, BbCommandSeparator, BbCommandShortcut, BbCommandVirtualizedGroup |
| ContextMenu | - | - | BbContextMenu, BbContextMenuCheckboxItem, BbContextMenuContent, BbContextMenuItem, BbContextMenuLabel, BbContextMenuRadioGroup, BbContextMenuRadioItem, BbContextMenuSeparator, BbContextMenuShortcut, BbContextMenuSub, BbContextMenuSubContent, BbContextMenuSubTrigger, BbContextMenuTrigger |
| CopyText | - | - | BbCopyText |
| CurrencyInput | - | - | BbCurrencyInput |
| DashboardGrid | - | - | BbDashboardGrid, BbDashboardWidget, BbDashboardWidgetContent, BbDashboardWidgetHeader |
| DataGrid | - | - | BbDataGrid, BbDataGridColumnFilter, BbDataGridColumnVisibility, BbDataGridDetailHeader, BbDataGridDetailRow, BbDataGridEditColumn, BbDataGridExpandColumn, BbDataGridHierarchyColumn, BbDataGridPropertyColumn, BbDataGridSelectColumn, BbDataGridTemplateColumn |
| DataMatrix | - | - | BbDataMatrix |
| DataTable | - | - | BbDataTable, BbDataTableColumn, BbDataTableToolbar |
| DataView | - | - | BbDataView, BbDataViewColumn, BbDataViewGridTemplate, BbDataViewListTemplate |
| DateInput | - | - | BbDateInput |
| DatePicker | - | - | BbDatePicker, BbDatePickerInput |
| DateRangePicker | - | - | BbDateRangePicker |
| DateTimePicker | - | - | BbDateTimePicker |
| Dialog | dialog | - | AlertDialog, BbDialog, BbDialogClose, BbDialogContent, BbDialogDescription, BbDialogFooter, BbDialogHeader, BbDialogProvider, BbDialogTitle, BbDialogTrigger, ComponentDialog, ConfirmDialog, DialogHeader, PromptDialog |
| Dock | - | - | BbDock, BbDockNode, BbDockPanel, BbDockTabGroup |
| Drawer | - | - | BbDrawer, BbDrawerClose, BbDrawerContent, BbDrawerDescription, BbDrawerFooter, BbDrawerHeader, BbDrawerItem, BbDrawerTitle, BbDrawerTrigger |
| DropdownMenu | dropdownmenu | - | BbDropdownMenu, BbDropdownMenuCheckboxItem, BbDropdownMenuContent, BbDropdownMenuGroup, BbDropdownMenuItem, BbDropdownMenuLabel, BbDropdownMenuRadioGroup, BbDropdownMenuRadioItem, BbDropdownMenuSeparator, BbDropdownMenuShortcut, BbDropdownMenuSub, BbDropdownMenuSubContent, BbDropdownMenuSubTrigger, BbDropdownMenuTrigger |
| DynamicForm | - | - | BbDynamicForm, BbFormSection |
| Empty | - | [`@blueprint/empty`](empty.md) (candidate) | BbEmpty |
| EventCalendar | - | - | BbEventCalendar |
| ExitPrompt | - | - | BbExitPrompt |
| Fab | - | - | BbFab |
| Field | - | - | BbField, BbFieldContent, BbFieldDescription, BbFieldError, BbFieldGroup, BbFieldLabel, BbFieldLegend, BbFieldSeparator, BbFieldSet, BbFieldTitle |
| FileUpload | - | - | BbFileUpload |
| FilterBuilder | - | - | BbFilterBuilder, BbFilterCondition, BbFilterGroup |
| FormFieldCascader | - | - | BbFormFieldCascader |
| FormFieldCheckbox | - | - | BbFormFieldCheckbox |
| FormFieldCheckboxGroup | - | - | BbFormFieldCheckboxGroup |
| FormFieldCombobox | - | - | BbFormFieldCombobox |
| FormFieldCurrencyInput | - | - | BbFormFieldCurrencyInput |
| FormFieldDateInput | - | - | BbFormFieldDateInput |
| FormFieldDatePicker | - | - | BbFormFieldDatePicker |
| FormFieldDateRangePicker | - | - | BbFormFieldDateRangePicker |
| FormFieldDateTimePicker | - | - | BbFormFieldDateTimePicker |
| FormFieldFileUpload | - | - | BbFormFieldFileUpload |
| FormFieldInput | - | - | BbFormFieldInput |
| FormFieldInputOTP | - | - | BbFormFieldInputOTP |
| FormFieldMaskedInput | - | - | BbFormFieldMaskedInput |
| FormFieldMonthPicker | - | - | BbFormFieldMonthPicker |
| FormFieldMultiSelect | - | - | BbFormFieldMultiSelect |
| FormFieldNativeSelect | - | - | BbFormFieldNativeSelect |
| FormFieldNumericInput | - | - | BbFormFieldNumericInput |
| FormFieldQuantityStepper | - | - | BbFormFieldQuantityStepper |
| FormFieldRadioGroup | - | - | BbFormFieldRadioGroup |
| FormFieldSelect | - | - | BbFormFieldSelect |
| FormFieldSwitch | - | - | BbFormFieldSwitch |
| FormFieldTagInput | - | - | BbFormFieldTagInput |
| FormFieldTextarea | - | - | BbFormFieldTextarea |
| FormFieldTimeInput | - | - | BbFormFieldTimeInput |
| FormFieldTimePicker | - | - | BbFormFieldTimePicker |
| FormFieldTreeSelect | - | - | BbFormFieldTreeSelect |
| FormWizard | - | - | BbFormWizard, BbWizardStep |
| Gantt | - | - | BbGantt, BbGanttColumn |
| Highlighter | - | [`@blueprint/highlighter`](highlighter.md) (candidate) | BbHighlighter |
| HoverCard | - | - | BbHoverCard, BbHoverCardContent, BbHoverCardTrigger |
| Image | - | [`@blueprint/image`](image.md) (candidate) | BbImage |
| Input | input | - | BbInput |
| InputField | - | - | BbInputField |
| InputGroup | - | - | BbInputGroup, BbInputGroupAddon, BbInputGroupButton, BbInputGroupInput, BbInputGroupText, BbInputGroupTextarea |
| InputOTP | - | - | BbInputOTP |
| Item | - | [`@blueprint/item`](item.md) (candidate) | BbItem, BbItemActions, BbItemContent, BbItemDescription, BbItemFooter, BbItemGroup, BbItemHeader, BbItemMedia, BbItemSeparator, BbItemTitle |
| Kbd | - | [`@blueprint/kbd`](kbd.md) (candidate) | BbKbd |
| Label | label | - | BbLabel |
| Link | - | [`@blueprint/link`](link.md) (candidate) | BbLink |
| ListBox | - | - | BbListBox |
| MarkdownEditor | - | - | BbMarkdownEditor |
| Marker | - | [`@blueprint/marker`](marker.md) (candidate) | BbMarker, BbMarkerContent, BbMarkerIcon |
| MaskedInput | - | - | BbMaskedInput |
| Menubar | - | - | BbMenubar, BbMenubarCheckboxItem, BbMenubarContent, BbMenubarItem, BbMenubarLabel, BbMenubarMenu, BbMenubarRadioGroup, BbMenubarRadioItem, BbMenubarSeparator, BbMenubarShortcut, BbMenubarSub, BbMenubarSubContent, BbMenubarSubTrigger, BbMenubarTrigger |
| Message | - | - | BbMessage, BbMessageAvatar, BbMessageContent, BbMessageFooter, BbMessageGroup, BbMessageHeader |
| MonthPicker | - | - | BbMonthPicker, BbMonthPickerPanel |
| Motion | - | - | BbHeightAnimation, BbMotion, BbPageTransition, BbRenderStateProvider, BbScreenTransition, BbSelectionIndicator |
| MultiSelect | - | - | BbMultiSelect, BbMultiSelectItem |
| NativeSelect | - | - | BbNativeSelect |
| NavigationMenu | - | - | BbNavigationMenu, BbNavigationMenuContent, BbNavigationMenuIndicator, BbNavigationMenuItem, BbNavigationMenuLink, BbNavigationMenuList, BbNavigationMenuTrigger, BbNavigationMenuViewport |
| NotificationBadge | - | [`@blueprint/notificationbadge`](notification-badge.md) (candidate) | BbNotificationBadge |
| NumericInput | - | - | BbNumericInput |
| Pagination | - | [`@blueprint/pagination`](pagination.md) (candidate) | BbPagination, BbPaginationContent, BbPaginationEllipsis, BbPaginationFirst, BbPaginationInfo, BbPaginationItem, BbPaginationLast, BbPaginationLink, BbPaginationNext, BbPaginationPageDisplay, BbPaginationPageSizeSelector, BbPaginationPrevious |
| PickList | - | - | BbPickList |
| PivotDataGrid | - | - | BbPivotDataGrid, BbPivotField, BbPivotValue |
| Popover | popover | - | BbPopover, BbPopoverContent, BbPopoverTrigger |
| Progress | - | [`@blueprint/progress`](progress.md) (candidate) | BbProgress |
| QrCode | - | - | BbQrCode |
| QuantityStepper | - | - | BbQuantityStepper |
| RadioGroup | radiogroup | - | BbRadioGroup, BbRadioGroupItem |
| RangeSlider | - | - | BbRangeSlider |
| Rating | - | [`@blueprint/rating`](rating.md) (candidate) | BbRating |
| Resizable | - | - | BbResizableHandle, BbResizablePanel, BbResizablePanelGroup |
| ResponsiveNav | - | - | BbResponsiveNavContent, BbResponsiveNavItems, BbResponsiveNavProvider, BbResponsiveNavTrigger |
| RichTextEditor | - | - | BbRichTextEditor |
| Scheduler | - | - | BbScheduler |
| ScrollArea | - | [`@blueprint/scrollarea`](scroll-area.md) (candidate) | BbScrollArea, BbScrollBar |
| ScrollToTop | - | - | BbScrollToTop |
| SectionHeader | - | [`@blueprint/section-header`](section-header.md) (candidate) | BbSectionHeader |
| Select | select | - | BbSelect, BbSelectContent, BbSelectGroup, BbSelectItem, BbSelectLabel, BbSelectTrigger, BbSelectValue |
| Separator | separator | - | BbSeparator |
| Sheet | sheet | - | BbSheet, BbSheetClose, BbSheetContent, BbSheetDescription, BbSheetFooter, BbSheetHeader, BbSheetTitle, BbSheetTrigger |
| Sidebar | - | - | BbSidebar, BbSidebarContent, BbSidebarFooter, BbSidebarGroup, BbSidebarGroupAction, BbSidebarGroupContent, BbSidebarGroupLabel, BbSidebarHeader, BbSidebarHeaderContent, BbSidebarHeaderInfo, BbSidebarInset, BbSidebarMenu, BbSidebarMenuAction, BbSidebarMenuBadge, BbSidebarMenuButton, BbSidebarMenuChevron, BbSidebarMenuItem, BbSidebarMenuSkeleton, BbSidebarMenuSub, BbSidebarMenuSubButton, BbSidebarMenuSubItem, BbSidebarPillInset, BbSidebarPillNav, BbSidebarPillNavItem, BbSidebarProvider, BbSidebarRail, BbSidebarSelectionIndicator, BbSidebarSeparator, BbSidebarTrigger |
| Signature | - | - | BbSignature |
| Skeleton | skeleton | - | BbSkeleton |
| Slider | - | [`@blueprint/slider`](slider.md) (candidate) | BbSlider |
| Sortable | - | - | BbSortable, BbSortableHandle |
| Spinner | - | [`@blueprint/spinner`](spinner.md) (candidate) | BbSpinner |
| SplitButton | - | - | BbSplitButton, BbSplitButtonItem, BbSplitButtonSeparator |
| Stepper | - | [`@blueprint/stepper`](stepper.md) (candidate) | BbStep, BbStepper |
| Switch | switch | - | BbSwitch |
| Tabs | tabs | - | BbTabs, BbTabsContent, BbTabsList, BbTabsTrigger |
| TagInput | - | - | BbTagInput |
| Textarea | textarea | - | BbTextarea |
| Theme | - | - | BbDarkModeToggle, BbThemeScope, BbThemeSwitcher |
| TimeInput | - | [`@blueprint/timeinput`](time-input.md) (candidate) | BbTimeInput |
| TimePicker | - | - | BbTimePicker |
| Timeline | - | [`@blueprint/timeline`](timeline.md) (candidate) | BbTimeline, BbTimelineConnector, BbTimelineContent, BbTimelineDescription, BbTimelineEmpty, BbTimelineHeader, BbTimelineIcon, BbTimelineItem, BbTimelineTime, BbTimelineTitle |
| Toast | toast | - | BbToast, BbToastProvider |
| Toggle | - | [`@blueprint/toggle`](toggle.md) (candidate) | BbToggle, BbToggleGroup, BbToggleGroupItem |
| Tooltip | tooltip | - | BbTooltip, BbTooltipContent, BbTooltipProvider, BbTooltipTrigger |
| TreeSelect | - | - | BbTreeSelect |
| TreeView | - | - | BbTreeItem, BbTreeView, TreeItemNode |
| Typography | - | [`@blueprint/typography`](typography.md) (candidate) | BbTypographyBlockquote, BbTypographyH1, BbTypographyH2, BbTypographyH3, BbTypographyH4, BbTypographyInlineCode, BbTypographyLarge, BbTypographyLead, BbTypographyMuted, BbTypographyP, BbTypographySmall |

## Primitives

| Blueprint family | Kit name match | Local registry | Blueprint parts |
| --- | --- | --- | --- |
| Accordion | - | - | BbAccordion, BbAccordionContent, BbAccordionItem, BbAccordionTrigger |
| AlertDialog | - | - | BbAlertDialog, BbAlertDialogAction, BbAlertDialogCancel, BbAlertDialogContent, BbAlertDialogDescription, BbAlertDialogOverlay, BbAlertDialogPortal, BbAlertDialogTitle, BbAlertDialogTrigger |
| Checkbox | - | - | BbCheckbox, BbCheckboxIndicator |
| Collapsible | - | - | BbCollapsible, BbCollapsibleContent, BbCollapsibleTrigger |
| ContextMenu | - | - | BbContextMenu, BbContextMenuCheckboxItem, BbContextMenuContent, BbContextMenuItem, BbContextMenuLabel, BbContextMenuSeparator, BbContextMenuTrigger |
| DashboardGrid | - | - | BbDashboardGrid, BbDashboardWidget |
| DataGrid | - | - | BbDataGrid, BbDataGridBody, BbDataGridCell, BbDataGridHeader, BbDataGridHeaderCell, BbDataGridRow |
| Dialog | - | - | BbDialog, BbDialogClose, BbDialogContent, BbDialogDescription, BbDialogOverlay, BbDialogPortal, BbDialogTitle, BbDialogTrigger |
| Direction | - | - | BbDirectionProvider |
| DropdownMenu | - | - | BbDropdownMenu, BbDropdownMenuCheckboxItem, BbDropdownMenuContent, BbDropdownMenuItem, BbDropdownMenuTrigger |
| Floating | - | - | BbFloatingPortal |
| HoverCard | - | - | BbHoverCard, BbHoverCardContent, BbHoverCardTrigger |
| Label | - | - | BbLabel |
| Menu | - | - | BbMenuRadioGroup, BbMenuRadioItem, BbMenuSub, BbMenuSubContent, BbMenuSubTrigger |
| Menubar | - | - | BbMenubar, BbMenubarCheckboxItem, BbMenubarContent, BbMenubarItem, BbMenubarLabel, BbMenubarMenu, BbMenubarSeparator, BbMenubarTrigger |
| NavigationMenu | - | - | BbNavigationMenu, BbNavigationMenuContent, BbNavigationMenuItem, BbNavigationMenuLink, BbNavigationMenuList, BbNavigationMenuTrigger |
| Popover | - | - | BbPopover, BbPopoverContent, BbPopoverTrigger |
| Portal | - | - | BbCategoryPortalHost, BbContainerPortalHost, BbOverlayPortalHost, BbPortalHost |
| Progress | - | - | BbProgress, BbProgressIndicator |
| RadioGroup | - | - | BbRadioGroup, BbRadioGroupItem |
| ScrollArea | - | - | BbScrollArea, BbScrollAreaScrollbar, BbScrollAreaThumb, BbScrollAreaViewport |
| Select | - | - | BbSelect, BbSelectContent, BbSelectItem, BbSelectTrigger, BbSelectValue |
| Separator | - | - | BbSeparator |
| Sheet | - | - | BbSheet, BbSheetClose, BbSheetContent, BbSheetDescription, BbSheetOverlay, BbSheetPortal, BbSheetTitle, BbSheetTrigger |
| SignaturePad | - | - | BbSignaturePad |
| Slider | - | - | BbSlider, BbSliderRange, BbSliderThumb, BbSliderTrack |
| Sortable | - | - | BbSortable |
| SwipeArea | - | - | BbSwipeArea |
| Switch | - | - | BbSwitch, BbSwitchThumb |
| Table | - | [`@blueprint/table`](table.md) (candidate) | BbTable, BbTableBody, BbTableCell, BbTableHeader, BbTableHeaderCell, BbTablePagination, BbTableRow |
| Tabs | - | - | BbTabs, BbTabsContent, BbTabsList, BbTabsTrigger |
| Toggle | - | [`@blueprint/toggle`](toggle.md) (candidate) | BbToggle, BbToggleGroup, BbToggleGroupItem |
| Tooltip | - | - | BbTooltip, BbTooltipContent, BbTooltipTrigger |
| TreeView | - | - | BbTreeItem, BbTreeView |

## Extensions

| Blueprint family | Kit name match | Local registry | Blueprint parts |
| --- | --- | --- | --- |
| Feather | - | - | FeatherIcon |
| FontAwesome | - | - | FontAwesomeIcon |
| Heroicons | - | - | HeroIcon |
| Lucide | - | - | LucideIcon |
| PdfViewer | - | - | BbPdfViewer |

## Native registry additions (not in Blueprint)

| Component | Local registry | Parts |
| --- | --- | --- |
| DescriptionList | [`@blueprint/descriptionlist`](description-list.md) (candidate) | DescriptionList, DescriptionListItem, DescriptionListTerm, DescriptionListDetails |
| Banner | [`@blueprint/banner`](banner.md) (candidate) | BannerIcon, BannerContent, BannerTitle, BannerDescription, BannerActions, Banner |
| SegmentedControl | [`@blueprint/segmentedcontrol`](segmented-control.md) (candidate) | SegmentedControl, SegmentedControlItem |
| Stat | [`@blueprint/stat`](stat.md) (candidate) | StatLabel, StatValue, StatDescription, StatIcon, Stat, StatDelta |
| NavTabs | [`@blueprint/navtabs`](nav-tabs.md) (candidate) | NavTabs, NavTab |
