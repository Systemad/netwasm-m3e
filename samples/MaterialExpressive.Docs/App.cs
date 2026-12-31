using System;
using System.Collections.Generic;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Routing;
using NwUi.Icons;
using MaterialExpressive.Docs.Components.UI;
using MaterialExpressive.Docs.Pages;
using MaterialExpressive.Docs.Shared;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Docs;

/// <summary>
/// Pure Material Design 3 Expressive showcase shell with dynamic color, contrast, motion scheme, RTL, and light/dark controls.
/// </summary>
public sealed class App : Component
{
    private static readonly (string Category, (string Path, string Title, Func<Node> Page)[] Items)[] ComponentGroups =
    [
        ("Actions", [
            ("/mdbutton", "Button", () => new MdButtonPage().Render()),
            ("/mdbuttongroup", "Button Group", () => new MdButtonGroupPage().Render()),
            ("/mdfab", "FAB", () => new MdFabPage().Render()),
            ("/mdiconbutton", "Icon Button", () => new MdIconButtonPage().Render()),
            ("/mdsplitbutton", "Split Button", () => new MdSplitButtonPage().Render()),
        ]),
        ("Inputs & Selection", [
            ("/mdcalendar", "Calendar", () => new MdCalendarPage().Render()),
            ("/mdcheckbox", "Checkbox", () => new MdCheckboxPage().Render()),
            ("/mdchip", "Chip", () => new MdChipPage().Render()),
            ("/mddatepicker", "Date Picker", () => new MdDatePickerPage().Render()),
            ("/mdlabel", "Label", () => new MdLabelPage().Render()),
            ("/mdradiogroup", "Radio Group", () => new MdRadioGroupPage().Render()),
            ("/mdsearchbar", "Search Bar", () => new MdSearchBarPage().Render()),
            ("/mdselect", "Select", () => new MdSelectPage().Render()),
            ("/mdslider", "Slider", () => new MdSliderPage().Render()),
            ("/mdswitch", "Switch", () => new MdSwitchPage().Render()),
            ("/mdtextfield", "Text Field", () => new MdTextFieldPage().Render()),
            ("/mdtimefield", "Time Field", () => new MdTimeFieldPage().Render()),
        ]),
        ("Navigation & Shell", [
            ("/mdappshell", "App Shell", () => new MdAppShellPage().Render()),
            ("/mdbreadcrumb", "Breadcrumb", () => new MdBreadcrumbPage().Render()),
            ("/mdfloatingnavbar", "Floating Nav Bar", () => new MdFloatingNavBarPage().Render()),
            ("/mdnavigationbar", "Navigation Bar", () => new MdNavigationBarPage().Render()),
            ("/mdnavigationdrawer", "Navigation Drawer", () => new MdNavigationDrawerPage().Render()),
            ("/mdnavigationrail", "Navigation Rail", () => new MdNavigationRailPage().Render()),
            ("/mdtabs", "Tabs", () => new MdTabsPage().Render()),
            ("/mdtoolbar", "Toolbar", () => new MdToolbarPage().Render()),
            ("/mdtopappbar", "Top App Bar", () => new MdTopAppBarPage().Render()),
        ]),
        ("Overlays & Feedback", [
            ("/mdaccordion", "Accordion", () => new MdAccordionPage().Render()),
            ("/mdalert", "Alert", () => new MdAlertPage().Render()),
            ("/mdalertdialog", "Alert Dialog", () => new MdAlertDialogPage().Render()),
            ("/mdbadge", "Badge", () => new MdBadgePage().Render()),
            ("/mdbottomsheet", "Bottom Sheet", () => new MdBottomSheetPage().Render()),
            ("/mdcollapsible", "Collapsible", () => new MdCollapsiblePage().Render()),
            ("/mddialog", "Dialog", () => new MdDialogPage().Render()),
            ("/mdhovercard", "Hover Card", () => new MdHoverCardPage().Render()),
            ("/mdloadingindicator", "Loading Indicator", () => new MdLoadingIndicatorPage().Render()),
            ("/mdmenu", "Menu", () => new MdMenuPage().Render()),
            ("/mdpopover", "Popover", () => new MdPopoverPage().Render()),
            ("/mdprogress", "Progress", () => new MdProgressPage().Render()),
            ("/mdskeleton", "Skeleton", () => new MdSkeletonPage().Render()),
            ("/mdsnackbar", "Snackbar", () => new MdSnackbarPage().Render()),
            ("/mdtooltip", "Tooltip", () => new MdTooltipPage().Render()),
        ]),
        ("Data & Layout", [
            ("/mdavatar", "Avatar", () => new MdAvatarPage().Render()),
            ("/mdbox", "Box", () => new MdBoxPage().Render()),
            ("/mdcard", "Card", () => new MdCardPage().Render()),
            ("/mdcarousel", "Carousel", () => new MdCarouselPage().Render()),
            ("/mdcenter", "Center", () => new MdCenterPage().Render()),
            ("/mdchart", "Chart", () => new MdChartPage().Render()),
            ("/mddatatable", "Data Table", () => new MdDataTablePage().Render()),
            ("/mddescriptionlist", "Description List", () => new MdDescriptionListPage().Render()),
            ("/mddivider", "Divider", () => new MdDividerPage().Render()),
            ("/mdgrid", "Grid", () => new MdGridPage().Render()),
            ("/mdicon", "Icon", () => new MdIconPage().Render()),
            ("/mdimage", "Image", () => new MdImagePage().Render()),
            ("/mdlist", "List", () => new MdListPage().Render()),
            ("/mdpaginator", "Paginator", () => new MdPaginatorPage().Render()),
            ("/mdstack", "Stack", () => new MdStackPage().Render()),
            ("/mdstepper", "Stepper", () => new MdStepperPage().Render()),
            ("/mdsurface", "Surface", () => new MdSurfacePage().Render()),
            ("/mdtable", "Table", () => new MdTablePage().Render()),
            ("/mdtypography", "Typography", () => new MdTypographyPage().Render()),
            ("/mdwrap", "Wrap", () => new MdWrapPage().Render()),
        ]),
    ];

    private static IEnumerable<(string Path, string Title, Func<Node> Page)> AllComponentPages()
    {
        foreach (var (_, items) in ComponentGroups)
            foreach (var item in items)
                yield return item;
    }

    private const string SideLinkClasses = "rounded-m3-full px-3 py-1.5 text-sm font-medium transition-colors duration-150 ease-m3-fast-effects ";

    private readonly Signal<bool> rtl = new(false);
    private readonly Signal<string> sidebarFilter = new("");
    private readonly Dictionary<string, Signal<bool>> groupOpen = CreateGroupState();

    private static Dictionary<string, Signal<bool>> CreateGroupState()
    {
        var map = new Dictionary<string, Signal<bool>>(StringComparer.Ordinal);
        foreach (var (category, _) in ComponentGroups)
            map[category] = new Signal<bool>(true);
        return map;
    }

    protected override Node Build()
    {
        SiteTheme.Hydrate();
        var dark = SiteTheme.Dark;
        _ = new Effect(() => SiteJs.ApplyDocumentTheme(dark.Value, SiteTheme.Style(), SiteTheme.Serialize()));
        return Div(
            Attr("class", () => dark.Value ? "font-sans dark [color-scheme:dark]" : "font-sans"),
            Attr("dir", () => rtl.Value ? "rtl" : "ltr"),
            Attr("data-m3-motion", () => SiteTheme.Motion.Value),
            Attr("style", SiteTheme.Style),
            Div(
                Class("flex h-dvh flex-col overflow-hidden bg-m3-surface text-m3-on-surface"),
                Header(
                    Class("z-40 flex h-16 shrink-0 items-center gap-2 border-b border-m3-outline-variant bg-m3-surface-container-low/95 px-4 backdrop-blur md:px-6"),
                    new MobileNav
                    {
                        ChildContent = new Slot(() => Spread(MobileLinks())),
                    },
                    Link("/", Class("font-semibold tracking-tight whitespace-nowrap text-m3-on-surface"), "MaterialExpressive"),
                    Span(Class("hidden rounded-m3-full bg-m3-tertiary-container px-2.5 py-0.5 text-xs font-medium text-m3-on-tertiary-container sm:inline"), "Expressive"),
                    Div(Class("flex-1")),
                    new MdButton
                    {
                        Variant = "text",
                        Size = "xs",
                        OnClick = () => rtl.Value = !rtl.Value,
                        ChildContent = new Slot(() => Span("RTL")),
                        Attributes =
                        [
                            Attr("data-testid", "dir-toggle"),
                            Attr("aria-pressed", () => rtl.Value ? "true" : "false"),
                            Attr("title", "Toggle right-to-left direction"),
                        ],
                    },
                    new MdButton
                    {
                        Variant = "tonal",
                        Size = "xs",
                        OnClick = () => dark.Value = !dark.Value,
                        ChildContent = new Slot(() => new Icon { Of = new Prop<IconData>(() => dark.Value ? Lucide.Sun : Lucide.Moon) }),
                        Attributes =
                        [
                            Attr("data-testid", "theme-toggle"),
                            Attr("aria-pressed", () => dark.Value ? "true" : "false"),
                            Attr("aria-label", () => dark.Value ? "Switch to light theme" : "Switch to dark theme"),
                        ],
                    },
                    new MdButton
                    {
                        Variant = "tonal",
                        Size = "xs",
                        Href = "https://github.com/Systemad/material-expressive",
                        ChildContent = new Slot(() => SvgEl("svg",
                            Attr("aria-hidden", "true"),
                            Attr("viewBox", "0 0 24 24"),
                            Class("size-4 fill-current"),
                            SvgEl("path", Attr("d", "M12 .297c-6.63 0-12 5.373-12 12 0 5.303 3.438 9.8 8.205 11.385.6.113.82-.258.82-.577 0-.285-.01-1.04-.015-2.04-3.338.724-4.042-1.61-4.042-1.61C4.422 18.07 3.633 17.7 3.633 17.7c-1.087-.744.084-.729.084-.729 1.205.084 1.838 1.236 1.838 1.236 1.07 1.835 2.809 1.305 3.495.998.108-.776.417-1.305.76-1.605-2.665-.3-5.466-1.332-5.466-5.93 0-1.31.465-2.38 1.235-3.22-.135-.303-.54-1.523.105-3.176 0 0 1.005-.322 3.3 1.23.96-.267 1.98-.399 3-.405 1.02.006 2.04.138 3 .405 2.28-1.552 3.285-1.23 3.285-1.23.645 1.653.24 2.873.12 3.176.765.84 1.23 1.91 1.23 3.22 0 4.61-2.805 5.625-5.475 5.92.42.36.81 1.096.81 2.22 0 1.606-.015 2.896-.015 3.286 0 .315.21.69.825.57C20.565 22.092 24 17.592 24 12.297c0-6.627-5.373-12-12-12")))),
                        Attributes =
                        [
                            Attr("target", "_blank"),
                            Attr("rel", "noopener"),
                            Attr("aria-label", "GitHub repository"),
                            Attr("title", "GitHub repository"),
                        ],
                    }),
                Div(
                    Class("mx-auto flex min-h-0 w-full max-w-6xl flex-1 gap-8 overflow-hidden px-4 md:px-6"),
                    El("aside",
                        Class("hidden w-56 shrink-0 flex-col border-e border-m3-outline-variant py-4 pe-3 md:flex"),
                        Div(
                            Class("mb-3 shrink-0"),
                            Div(
                                Class("flex items-center gap-2 rounded-m3-full border border-m3-outline-variant/70 bg-m3-surface-container-low px-3 py-1.5 focus-within:border-m3-primary"),
                                SvgEl("svg",
                                    Attr("aria-hidden", "true"),
                                    Attr("viewBox", "0 0 24 24"),
                                    Class("size-4 shrink-0 fill-none stroke-current text-m3-on-surface-variant"),
                                    Attr("stroke-width", "2"),
                                    Attr("stroke-linecap", "round"),
                                    Attr("stroke-linejoin", "round"),
                                    SvgEl("circle", Attr("cx", "11"), Attr("cy", "11"), Attr("r", "8")),
                                    SvgEl("path", Attr("d", "m21 21-4.3-4.3"))),
                                Input(
                                    Type("text"),
                                    Attr("aria-label", "Filter components"),
                                    Attr("placeholder", "Filter components..."),
                                    Html.Value(() => sidebarFilter.Value),
                                    OnInput(e => sidebarFilter.Value = e.Value ?? ""),
                                    Class("min-w-0 flex-1 bg-transparent text-xs text-m3-on-surface outline-none placeholder:text-m3-on-surface-variant/80")),
                                When(
                                    () => !string.IsNullOrEmpty(sidebarFilter.Value),
                                    () => Button(
                                        Type("button"),
                                        Attr("aria-label", "Clear filter"),
                                        OnClick(() => sidebarFilter.Value = ""),
                                        Class("inline-flex size-5 shrink-0 cursor-pointer items-center justify-center rounded-m3-full text-m3-on-surface-variant hover:bg-m3-on-surface/10"),
                                        SvgEl("svg",
                                            Attr("aria-hidden", "true"),
                                            Attr("viewBox", "0 0 24 24"),
                                            Class("size-3.5 fill-none stroke-current"),
                                            Attr("stroke-width", "2.2"),
                                            Attr("stroke-linecap", "round"),
                                            SvgEl("path", Attr("d", "M6 6l12 12M18 6 6 18"))))))),
                        Nav(
                            Attr("aria-label", "M3 Expressive components"),
                            Class("flex min-h-0 flex-1 flex-col gap-3 overflow-y-auto pe-1"),
                            Spread(SideLinks()))),
                    Main(
                        Attr("tabindex", "0"),
                        Class("min-w-0 flex-1 overflow-y-auto px-2 py-8 focus:outline-none"),
                        new DirectionProvider
                        {
                            Dir = new Prop<string>(() => rtl.Value ? "rtl" : "ltr"),
                            ChildContent = new Slot(() => DynamicComponent(() => rtl.Value ? RightToLeft : LeftToRight)),
                        }))));
    }

    private static readonly Func<Component> LeftToRight = () => new PageRoutes();

    private static readonly Func<Component> RightToLeft = () => new PageRoutes();

    private sealed class PageRoutes : Component
    {
        protected override Node Build()
        {
            var routes = new List<Route>
            {
                Route("/", () => new HomePage().Render(), title: "MaterialExpressive"),
                Route("/themes", () => new ThemesPage().Render(), title: "Dynamic Theme - MaterialExpressive"),
                Route("/agents", () => new AgentsPage().Render(), title: "Agents & LLMs - MaterialExpressive"),
            };

            foreach (var (path, title, page) in AllComponentPages())
            {
                routes.Add(Route(path, page, title: title + " - MaterialExpressive"));
            }

            return Div(Routes(NotFound, [.. routes]));
        }
    }

    private static string CurrentPath => Router.Current?.PathName ?? "/";

    private Content[] SideLinks()
    {
        var groups = new List<Content>();

        // Top Docs & Agents section (hidden when actively filtering components)
        groups.Add(When(
            () => sidebarFilter.Value.Trim().Length == 0,
            () => Div(
                Class("flex flex-col gap-0.5 pb-1"),
                SideHeading("Docs"),
                SideLink("/", "Overview"),
                SideLink("/themes", "Dynamic Theme"),
                SideLink("/agents", "Agents & LLMs"))));

        for (var i = 0; i < ComponentGroups.Length; i++)
        {
            var (category, items) = ComponentGroups[i];
            var open = groupOpen[category];

            bool Matches(string title, string path)
            {
                var q = sidebarFilter.Value.Trim();
                if (q.Length == 0) return true;
                return title.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0
                    || path.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0
                    || category.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
            }

            int MatchCount()
            {
                var count = 0;
                foreach (var (path, title, _) in items)
                    if (Matches(title, path)) count++;
                return count;
            }

            var itemLinks = new List<Content>();
            foreach (var (path, title, _) in items)
            {
                var p = path;
                var t = title;
                itemLinks.Add(When(() => Matches(t, p), () => SideLink(p, t)));
            }

            groups.Add(When(
                () => MatchCount() > 0,
                () => Div(
                    Class("flex flex-col gap-0.5 border-t border-m3-outline-variant/50 pt-3"),
                    Button(
                        Type("button"),
                        Attr("aria-expanded", () => (open.Value || sidebarFilter.Value.Trim().Length > 0) ? "true" : "false"),
                        OnClick(() => open.Value = !open.Value),
                        Class("mb-1 flex w-full cursor-pointer items-center justify-between gap-2 rounded-m3-sm px-2 py-1 text-start text-[11px] font-bold uppercase tracking-wider text-m3-on-surface-variant transition-colors hover:bg-m3-on-surface/8 hover:text-m3-on-surface"),
                        Span(Class("truncate"), category),
                        Span(
                            Class("inline-flex shrink-0 items-center gap-1"),
                            Span(Class("rounded-m3-full bg-m3-surface-container-high px-1.5 py-0.5 text-[10px] font-semibold tabular-nums text-m3-on-surface-variant"), Text(() => MatchCount().ToString())),
                            SvgEl("svg",
                                Attr("aria-hidden", "true"),
                                Attr("viewBox", "0 0 24 24"),
                                Attr("class", () => "size-3.5 fill-none stroke-current transition-transform duration-250 ease-m3-fast-spatial motion-reduce:transition-none " + ((open.Value || sidebarFilter.Value.Trim().Length > 0) ? "rotate-0" : "-rotate-90 rtl:rotate-90")),
                                Attr("stroke-width", "2.2"),
                                Attr("stroke-linecap", "round"),
                                Attr("stroke-linejoin", "round"),
                                SvgEl("path", Attr("d", "m6 9 6 6 6-6"))))),
                    Div(
                        Attr("class", () => "grid transition-[grid-template-rows,opacity] duration-250 ease-[cubic-bezier(0.2,0,0,1)] motion-reduce:transition-none " +
                            ((open.Value || sidebarFilter.Value.Trim().Length > 0) ? "grid-rows-[1fr] opacity-100" : "grid-rows-[0fr] opacity-0")),
                        Div(
                            Class("overflow-hidden"),
                            Div(Class("flex flex-col gap-0.5"), Spread([.. itemLinks])))))));
        }

        groups.Add(When(
            () =>
            {
                var q = sidebarFilter.Value.Trim();
                if (q.Length == 0) return false;
                foreach (var (cat, items) in ComponentGroups)
                {
                    if (cat.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) return false;
                    foreach (var (p, t, _) in items)
                        if (t.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || p.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                            return false;
                }
                return true;
            },
            () => P(Class("px-3 py-4 text-xs text-m3-on-surface-variant"), "No matching components.")));

        return [.. groups];
    }

    private static Content[] MobileLinks()
    {
        var links = new List<Content>
        {
            SideHeading("Docs"),
            SideLink("/", "Overview"),
            SideLink("/themes", "Dynamic Theme"),
            SideLink("/agents", "Agents & LLMs"),
            new Separator { Attributes = [Class("my-2")] },
        };

        foreach (var (category, items) in ComponentGroups)
        {
            links.Add(SideHeading(category));
            foreach (var (path, title, _) in items)
            {
                links.Add(SideLink(path, title));
            }
        }

        return [.. links];
    }

    private static Element SideHeading(string text) =>
        P(Class("mb-1.5 px-3 text-xs font-bold uppercase tracking-wider text-m3-on-surface-variant"), text);

    private static Element SideLink(string path, string title)
    {
        Func<bool> active = () => Router.Current is { } r && r.IsActive(path, exact: true);
        return Link(
            path,
            Attr("class", () => SideLinkClasses + (active()
                ? "bg-m3-secondary-container text-m3-on-secondary-container"
                : "text-m3-on-surface-variant hover:bg-m3-on-surface/8 hover:text-m3-on-surface")),
            Attr("aria-current", () => active() ? "page" : null),
            title);
    }

    private static Node NotFound() =>
        Section(
            Class("flex flex-col gap-2"),
            H1(Class("text-2xl font-semibold"), "Not found"),
            P(Class("text-m3-on-surface-variant"), "Nothing lives at ", Code(Text(() => CurrentPath)), "."),
            Link("/", Class("text-m3-primary underline"), "Back to overview"));
}
