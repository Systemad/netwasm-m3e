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
/// Docs showcase shell modeled after NetWasm.UI.Kit's Showcase: top header with official Kit theme picker,
/// RTL and light/dark toggles, left sidebar with an "Extra" heading listing NetWasmBlueprint registry components,
/// and routed content.
/// </summary>
public sealed class App : Component
{
    private static readonly (string Path, string Title, Func<Node> Page)[] ExtraPages =
    [
        ("/appbar", "App Bar", () => new AppBarPage().Render()),
        ("/aspectratio", "Aspect Ratio", () => new AspectRatioPage().Render()),
        ("/banner", "Banner", () => new BannerPage().Render()),
        ("/bottomnav", "Bottom Nav", () => new BottomNavPage().Render()),
        ("/bpavatar", "BpAvatar", () => new AvatarPage().Render()),
        ("/bpprogress", "BpProgress", () => new ProgressPage().Render()),
        ("/bpspinner", "BpSpinner", () => new SpinnerPage().Render()),
        ("/bptoggle", "BpToggle", () => new TogglePage().Render()),
        ("/buttongroup", "Button Group", () => new ButtonGroupPage().Render()),
        ("/chip", "Chip", () => new ChipPage().Render()),
        ("/descriptionlist", "Description List", () => new DescriptionListPage().Render()),
        ("/highlighter", "Highlighter", () => new HighlighterPage().Render()),
        ("/image", "Image", () => new ImagePage().Render()),
        ("/item", "Item", () => new ItemPage().Render()),
        ("/marker", "Marker", () => new MarkerPage().Render()),
        ("/navtabs", "Nav Tabs", () => new NavTabsPage().Render()),
        ("/notificationbadge", "Notification Badge", () => new NotificationBadgePage().Render()),
        ("/rating", "Rating", () => new RatingPage().Render()),
        ("/scrollarea", "Scroll Area", () => new ScrollAreaPage().Render()),
        ("/sectionheader", "Section Header", () => new SectionHeaderPage().Render()),
        ("/segmentedcontrol", "SegmentedControl", () => new SegmentedControlPage().Render()),
        ("/slider", "Slider", () => new SliderPage().Render()),
        ("/stat", "Stat", () => new StatPage().Render()),
        ("/stepper", "Stepper", () => new StepperPage().Render()),
        ("/textlink", "TextLink", () => new LinkPage().Render()),
        ("/timeinput", "Time Input", () => new TimeInputPage().Render()),
        ("/timeline", "Timeline", () => new TimelinePage().Render()),
        ("/typography", "Typography", () => new TypographyPage().Render()),
    ];

    private const string LinkClasses = "rounded-md px-3 py-1.5 text-sm transition-colors hover:bg-accent hover:text-accent-foreground ";

    private readonly Signal<bool> rtl = new(false);

    protected override Node Build()
    {
        var dark = SiteTheme.Dark;
        _ = new Effect(() => SiteJs.ApplyDocumentTheme(dark.Value, SiteTheme.Style() ?? ""));
        return Div(
            Attr("class", () => dark.Value ? "font-sans dark [color-scheme:dark]" : "font-sans"),
            Attr("dir", () => rtl.Value ? "rtl" : "ltr"),
            Attr("style", SiteTheme.Style),
            Div(
                Class("min-h-screen bg-background text-foreground"),
                Header(
                    Class("sticky top-0 z-40 flex h-14 items-center gap-1 border-b bg-background/95 px-4 backdrop-blur sm:gap-2 md:px-6"),
                    new MobileNav
                    {
                        ChildContent = new Slot(() => Spread(MobileLinks())),
                    },
                    Link("/", Class("font-semibold whitespace-nowrap"), "NetWasmBlueprint"),
                    Span(Class("hidden text-xs text-muted-foreground sm:inline"), "v0.1.0"),
                    Nav(
                        Attr("aria-label", "Main"),
                        Class("ms-4 hidden items-center gap-1 md:flex"),
                        TopLink("/", "Overview"),
                        TopLink("/appbar", "Extra"),
                        TopLink("/themes", "Themes")),
                    Div(Class("flex-1")),
                    new ThemePicker(),
                    new Button
                    {
                        Variant = "ghost",
                        Size = "sm",
                        ChildContent = new Slot(() => Span("RTL")),
                        Attributes =
                        [
                            Attr("data-testid", "dir-toggle"),
                            Attr("aria-pressed", () => rtl.Value ? "true" : "false"),
                            Attr("title", "Toggle right-to-left direction"),
                            OnClick(() => rtl.Value = !rtl.Value),
                        ],
                    },
                    new Button
                    {
                        Variant = "ghost",
                        Size = "icon",
                        ChildContent = new Slot(() => new Icon { Of = new Prop<IconData>(() => dark.Value ? Lucide.Sun : Lucide.Moon) }),
                        Attributes =
                        [
                            Attr("data-testid", "theme-toggle"),
                            Attr("aria-pressed", () => dark.Value ? "true" : "false"),
                            Attr("aria-label", () => dark.Value ? "Switch to light theme" : "Switch to dark theme"),
                            OnClick(() => dark.Value = !dark.Value),
                        ],
                    }),
                Div(
                    Class("mx-auto flex max-w-6xl gap-10 px-4 md:px-6"),
                    El("aside",
                        Class("sticky top-14 hidden h-[calc(100vh-3.5rem)] w-48 shrink-0 overflow-y-auto border-e py-8 pe-4 md:block"),
                        Nav(
                            Attr("aria-label", "Extra components"),
                            Class("flex flex-col gap-1"),
                            Spread(SideLinks()))),
                    Main(
                        Class("min-w-0 flex-1 py-8"),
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
                Route("/", () => new HomePage().Render(), title: "NetWasmBlueprint"),
                Route("/themes", () => new ThemesPage().Render(), title: "Themes - NetWasmBlueprint"),
            };

            foreach (var (path, title, page) in ExtraPages)
            {
                routes.Add(Route(path, page, title: title + " - NetWasmBlueprint"));
            }

            return Div(Routes(NotFound, [.. routes]));
        }
    }

    private static string CurrentPath => Router.Current?.PathName ?? "/";

    private static bool IsExtraPage(string path) => Array.Exists(ExtraPages, p => p.Path == path);

    private static Content[] SideLinks()
    {
        var links = new List<Content>
        {
            SideHeading("Extra"),
        };

        foreach (var (path, title, _) in ExtraPages)
        {
            links.Add(SideLink(path, title));
        }

        return [.. links];
    }

    private static Content[] MobileLinks()
    {
        var links = new List<Content>
        {
            SideLink("/", "Overview"),
            SideLink("/themes", "Themes"),
            new Separator { Attributes = [Class("my-2")] },
            SideHeading("Extra"),
        };

        foreach (var (path, title, _) in ExtraPages)
        {
            links.Add(SideLink(path, title));
        }

        return [.. links];
    }

    private static Element TopLink(string path, string title)
    {
        Func<bool> active = () => Router.Current is { } r
            && (path == "/appbar" ? IsExtraPage(r.PathName) : r.IsActive(path, exact: true));
        return Link(
            path,
            Attr("class", () => LinkClasses + (active() ? "font-medium text-foreground" : "text-muted-foreground")),
            Attr("aria-current", () => active() ? "page" : null),
            title);
    }

    private static Element SideHeading(string text) =>
        P(Class("mb-1 px-3 text-xs font-semibold uppercase tracking-wider text-muted-foreground"), text);

    private static Element SideLink(string path, string title)
    {
        Func<bool> active = () => Router.Current is { } r && r.IsActive(path, exact: true);
        return Link(
            path,
            Attr("class", () => LinkClasses + (active() ? "bg-accent font-medium text-accent-foreground" : "text-muted-foreground")),
            Attr("aria-current", () => active() ? "page" : null),
            title);
    }

    private static Node NotFound() =>
        Section(
            Class("flex flex-col gap-2"),
            H1(Class("text-2xl font-semibold"), "Not found"),
            P(Class("text-muted-foreground"), "Nothing lives at ", Code(Text(() => CurrentPath)), "."),
            Link("/", Class("underline"), "Back to overview"));
}
