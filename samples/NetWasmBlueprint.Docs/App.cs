using System;
using System.Collections.Generic;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Routing;
using NwUi.Icons;
using NetWasmBlueprint.Docs.Components.UI;
using NetWasmBlueprint.Docs.Pages;
using NetWasmBlueprint.Docs.Shared;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Docs;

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
            ("/mdcheckbox", "Checkbox", () => new MdCheckboxPage().Render()),
            ("/mdchip", "Chip", () => new MdChipPage().Render()),
            ("/mdradiogroup", "Radio Group", () => new MdRadioGroupPage().Render()),
            ("/mdsearchbar", "Search Bar", () => new MdSearchBarPage().Render()),
            ("/mdselect", "Select", () => new MdSelectPage().Render()),
            ("/mdslider", "Slider", () => new MdSliderPage().Render()),
            ("/mdswitch", "Switch", () => new MdSwitchPage().Render()),
            ("/mdtextfield", "Text Field", () => new MdTextFieldPage().Render()),
        ]),
        ("Navigation & Shell", [
            ("/mdappshell", "App Shell", () => new MdAppShellPage().Render()),
            ("/mdnavigationbar", "Navigation Bar", () => new MdNavigationBarPage().Render()),
            ("/mdnavigationdrawer", "Navigation Drawer", () => new MdNavigationDrawerPage().Render()),
            ("/mdnavigationrail", "Navigation Rail", () => new MdNavigationRailPage().Render()),
            ("/mdtabs", "Tabs", () => new MdTabsPage().Render()),
            ("/mdtoolbar", "Toolbar", () => new MdToolbarPage().Render()),
            ("/mdtopappbar", "Top App Bar", () => new MdTopAppBarPage().Render()),
        ]),
        ("Mobile Only", [
            ("/mdfloatingnavbar", "Floating Nav Bar", () => new MdFloatingNavBarPage().Render()),
        ]),
        ("Overlays & Feedback", [
            ("/mdaccordion", "Accordion", () => new MdAccordionPage().Render()),
            ("/mdbadge", "Badge", () => new MdBadgePage().Render()),
            ("/mdbottomsheet", "Bottom Sheet", () => new MdBottomSheetPage().Render()),
            ("/mddialog", "Dialog", () => new MdDialogPage().Render()),
            ("/mdhovercard", "Hover Card", () => new MdHoverCardPage().Render()),
            ("/mdloadingindicator", "Loading Indicator", () => new MdLoadingIndicatorPage().Render()),
            ("/mdmenu", "Menu", () => new MdMenuPage().Render()),
            ("/mdprogress", "Progress", () => new MdProgressPage().Render()),
            ("/mdskeleton", "Skeleton", () => new MdSkeletonPage().Render()),
            ("/mdsnackbar", "Snackbar", () => new MdSnackbarPage().Render()),
            ("/mdtooltip", "Tooltip", () => new MdTooltipPage().Render()),
        ]),
        ("Data & Layout", [
            ("/mdavatar", "Avatar", () => new MdAvatarPage().Render()),
            ("/mdcard", "Card", () => new MdCardPage().Render()),
            ("/mdcarousel", "Carousel", () => new MdCarouselPage().Render()),
            ("/mddatatable", "Data Table", () => new MdDataTablePage().Render()),
            ("/mddivider", "Divider", () => new MdDividerPage().Render()),
            ("/mdgrid", "Grid", () => new MdGridPage().Render()),
            ("/mdlist", "List", () => new MdListPage().Render()),
            ("/mdpaginator", "Paginator", () => new MdPaginatorPage().Render()),
            ("/mdstepper", "Stepper", () => new MdStepperPage().Render()),
            ("/mdsurface", "Surface", () => new MdSurfacePage().Render()),
            ("/mdtable", "Table", () => new MdTablePage().Render()),
            ("/mdtypography", "Typography", () => new MdTypographyPage().Render()),
        ]),
    ];

    private static IEnumerable<(string Path, string Title, Func<Node> Page)> AllComponentPages()
    {
        foreach (var (_, items) in ComponentGroups)
            foreach (var item in items)
                yield return item;
    }

    private const string LinkClasses = "rounded-m3-full px-4 py-2 text-sm font-medium transition-colors duration-150 ease-m3-fast-effects ";

    private readonly Signal<bool> rtl = new(false);

    protected override Node Build()
    {
        var dark = SiteTheme.Dark;
        _ = new Effect(() => SiteJs.ApplyDocumentTheme(dark.Value, SiteTheme.Style()));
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
                    Link("/", Class("font-semibold tracking-tight whitespace-nowrap text-m3-on-surface"), "NetWasm M3E"),
                    Span(Class("hidden rounded-m3-full bg-m3-tertiary-container px-2.5 py-0.5 text-xs font-medium text-m3-on-tertiary-container sm:inline"), "Expressive"),
                    Nav(
                        Attr("aria-label", "Main"),
                        Class("ms-4 hidden items-center gap-1 md:flex"),
                        TopLink("/", "Overview"),
                        TopLink("/mdbutton", "Components"),
                        TopLink("/themes", "Dynamic Theme")),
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
                    }),
                Div(
                    Class("mx-auto flex min-h-0 w-full max-w-6xl flex-1 gap-8 overflow-hidden px-4 md:px-6"),
                    El("aside",
                        Class("hidden w-52 shrink-0 overflow-y-auto border-e border-m3-outline-variant py-6 pe-4 md:block"),
                        Nav(
                            Attr("aria-label", "M3 Expressive components"),
                            Class("flex flex-col gap-5"),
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
                Route("/", () => new HomePage().Render(), title: "NetWasm M3E"),
                Route("/themes", () => new ThemesPage().Render(), title: "Dynamic Theme - NetWasm M3E"),
            };

            foreach (var (path, title, page) in AllComponentPages())
            {
                routes.Add(Route(path, page, title: title + " - NetWasm M3E"));
            }

            return Div(Routes(NotFound, [.. routes]));
        }
    }

    private static string CurrentPath => Router.Current?.PathName ?? "/";

    private static bool IsComponentPage(string path)
    {
        foreach (var (p, _, _) in AllComponentPages())
            if (p == path) return true;
        return false;
    }

    private static Content[] SideLinks()
    {
        var groups = new List<Content>();
        foreach (var (category, items) in ComponentGroups)
        {
            var sectionItems = new List<Content> { SideHeading(category) };
            foreach (var (path, title, _) in items)
            {
                sectionItems.Add(SideLink(path, title));
            }
            groups.Add(Div(Class("flex flex-col gap-0.5"), Spread([.. sectionItems])));
        }

        return [.. groups];
    }

    private static Content[] MobileLinks()
    {
        var links = new List<Content>
        {
            SideLink("/", "Overview"),
            SideLink("/themes", "Dynamic Theme"),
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

    private static Element TopLink(string path, string title)
    {
        Func<bool> active = () => Router.Current is { } r
            && (path == "/mdbutton" ? IsComponentPage(r.PathName) : r.IsActive(path, exact: true));
        return Link(
            path,
            Attr("class", () => LinkClasses + (active()
                ? "bg-m3-secondary-container text-m3-on-secondary-container"
                : "text-m3-on-surface-variant hover:bg-m3-on-surface/8 hover:text-m3-on-surface")),
            Attr("aria-current", () => active() ? "page" : null),
            title);
    }

    private static Element SideHeading(string text) =>
        P(Class("mb-1.5 px-4 text-[13px] font-bold uppercase tracking-wider text-m3-on-surface"), text);

    private static Element SideLink(string path, string title)
    {
        Func<bool> active = () => Router.Current is { } r && r.IsActive(path, exact: true);
        return Link(
            path,
            Attr("class", () => LinkClasses + (active()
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
