using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Tests;

[NotInParallel]
public sealed class M3BatchCDTests
{
    private sealed record Row(string Name, int Score);

    [Test]
    public async Task MdNavigationDrawerMdMenuMdSelectAndMdSplitButtonWrapPrimitives()
    {
        using var drawerView = TestRenderer.Render(new MdNavigationDrawer
        {
            ChildContent = new Slot(() => Spread(
                new MdNavigationDrawerTrigger { ChildContent = new Slot("Menu") },
                new MdNavigationDrawerContent
                {
                    ChildContent = new Slot(() => Spread(
                        new MdNavigationDrawerTitle { ChildContent = new Slot("Nav") },
                        new MdNavigationDrawerItem { Active = true, ChildContent = new Slot("Inbox") })),
                })),
        });
        await Assert.That(drawerView.Find("[data-slot=md-navigation-drawer-item]").GetAttribute("aria-current")).IsEqualTo("page");
        drawerView.Dispose();

        using var menuView = TestRenderer.Render(new MdMenu
        {
            ChildContent = new Slot(() => Spread(
                new MdMenuTrigger { ChildContent = new Slot("Open") },
                new MdMenuContent
                {
                    Variant = MdMenuContent.Variants.Vibrant,
                    ChildContent = new Slot(() => new MdMenuItem { ChildContent = new Slot("Edit") }.Render()),
                })),
        });
        await Assert.That(menuView.Find("[data-slot=md-menu-content]").GetAttribute("data-variant")).IsEqualTo("vibrant");
        menuView.Dispose();

        using var selectView = TestRenderer.Render(new MdSelect
        {
            DefaultValue = "a",
            ChildContent = new Slot(() => Spread(
                new MdSelectTrigger { Variant = MdSelectTrigger.Variants.Filled, ChildContent = new Slot(() => new MdSelectValue { Placeholder = "Pick" }.Render()) },
                new MdSelectContent { ChildContent = new Slot(() => new MdSelectItem { Value = "a", ChildContent = new Slot("Alpha") }.Render()) })),
        });
        await Assert.That(selectView.Find("[data-slot=md-select-trigger]").GetAttribute("data-variant")).IsEqualTo("filled");
        selectView.Dispose();

        var clicked = false;
        using var splitView = TestRenderer.Render(new MdSplitButton
        {
            OnClick = () => clicked = true,
            Leading = new Slot("Save"),
            MenuItems = new Slot(() => new MdMenuItem { ChildContent = new Slot("Draft") }.Render()),
        });
        splitView.Click(splitView.Find("[data-slot=md-split-button-action]"));
        await Assert.That(clicked).IsTrue();
    }

    [Test]
    public async Task MdTooltipMdAccordionAndMdSearchBarRenderAndInteract()
    {
        using var ttView = TestRenderer.Render(new MdTooltipProvider
        {
            ChildContent = new Slot(() => new MdTooltip
            {
                ChildContent = new Slot(() => Spread(
                    new MdTooltipTrigger { ChildContent = new Slot("Hint") },
                    new MdTooltipContent { Variant = MdTooltipContent.Variants.Rich, ChildContent = new Slot("Details") })),
            }.Render()),
        });
        await Assert.That(ttView.Find("[data-slot=md-tooltip-content]").GetAttribute("data-variant")).IsEqualTo("rich");
        ttView.Dispose();

        using var accView = TestRenderer.Render(new MdAccordion
        {
            DefaultValue = "one",
            ChildContent = new Slot(() => new MdAccordionItem
            {
                Value = "one",
                ChildContent = new Slot(() => Spread(
                    new MdAccordionTrigger { ChildContent = new Slot("Q1") },
                    new MdAccordionContent { ChildContent = new Slot("A1") })),
            }.Render()),
        });
        await Assert.That(accView.Find("[data-slot=md-accordion-item]").GetAttribute("data-state")).IsEqualTo("open");
        accView.Dispose();

        using var searchView = TestRenderer.Render(new MdSearchBar
        {
            ChildContent = new Slot(() => Spread(
                new MdSearchInput { Placeholder = "Find..." },
                new MdSearchList
                {
                    ChildContent = new Slot(() => new MdSearchItem { Value = "Button", ChildContent = new Slot("Button") }.Render()),
                })),
        });
        await Assert.That(searchView.Find("[data-slot=md-search-input]").GetAttribute("placeholder")).IsEqualTo("Find...");
    }

    [Test]
    public async Task MdPaginatorMdDataTableMdStepperAndMdCarouselWorkProperly()
    {
        var page = new Signal<int>(1);
        using var pagView = TestRenderer.Render(new MdPaginator { Page = page, TotalItems = 25, PageSize = 10 });
        await Assert.That(pagView.Find("[data-slot=md-paginator-range]").Text).IsEqualTo("1–10 of 25");
        pagView.Click(pagView.Find("[data-slot=md-paginator-next]"));
        await Assert.That(page.Value).IsEqualTo(2);
        await Assert.That(pagView.Find("[data-slot=md-paginator-range]").Text).IsEqualTo("11–20 of 25");
        pagView.Dispose();

        var rows = new[] { new Row("Bravo", 2), new Row("Alpha", 1), new Row("Charlie", 3) };
        var cols = new MdDataColumn<Row>[]
        {
            new() { Key = "name", Header = "Name", Value = r => r.Name },
            new() { Key = "score", Header = "Score", Value = r => r.Score.ToString(), SortBy = r => r.Score },
        };
        using var dtView = TestRenderer.Render(new MdDataTable<Row> { Items = rows, Columns = cols, Filterable = true, PageSize = 2 });
        await Assert.That(dtView.FindAll("[data-slot=md-data-table-row]").Count).IsEqualTo(2);
        dtView.Click(dtView.Find("[data-column=name]"));
        await Assert.That(dtView.FindAll("[data-slot=md-data-table-row]")[0].Text).Contains("Alpha");
        dtView.Dispose();

        var step = new Signal<int>(0);
        using var stepView = TestRenderer.Render(new MdStepper
        {
            ActiveStep = step,
            ChildContent = new Slot(() => Spread(
                new MdStep { Index = 0, Title = "One", ChildContent = new Slot("First") },
                new MdStep { Index = 1, Title = "Two", ChildContent = new Slot("Second") })),
        });
        stepView.Click(stepView.FindAll("[data-slot=md-step-trigger]")[1]);
        await Assert.That(step.Value).IsEqualTo(1);
        await Assert.That(stepView.Find("[data-slot=md-step][data-state=active] [data-slot=md-step-content]").Text).IsEqualTo("Second");
        await Assert.That(stepView.FindAll("[data-slot=md-step-panel]")[0].GetAttribute("data-state")).IsEqualTo("closed");
        stepView.Dispose();

        var slideIdx = new Signal<int>(0);
        using var carView = TestRenderer.Render(new MdCarousel
        {
            Mode = MdCarousel.Modes.Hero,
            ActiveIndex = slideIdx,
            Loop = true,
            Label = "Featured",
            ChildContent = new Slot(() => Spread(
                new MdCarouselItem { Title = "Slide 1", ChildContent = new Slot("Slide 1") },
                new MdCarouselItem { Title = "Slide 2", ChildContent = new Slot("Slide 2") })),
        });
        await Assert.That(carView.Find("[data-slot=md-carousel-item]").GetAttribute("data-size")).IsEqualTo("hero");
        carView.Click(carView.Find("[data-slot=md-carousel-next]"));
        await Assert.That(slideIdx.Value).IsEqualTo(1);
        carView.Click(carView.Find("[data-slot=md-carousel-next]"));
        await Assert.That(slideIdx.Value).IsEqualTo(0);
        carView.Dispose();

        await Assert.That(MdList.Classes(MdList.Variants.Segmented)).Contains("gap-0.5");

        using var hcView = TestRenderer.Render(new MdHoverCard
        {
            ChildContent = new Slot(() => Spread(
                new MdHoverCardTrigger { ChildContent = new Slot("@m3e") },
                new MdHoverCardContent { ChildContent = new Slot("Preview card") })),
        });
        await Assert.That(hcView.Find("[data-slot=md-hover-card-trigger]").Text).IsEqualTo("@m3e");
        hcView.Dispose();
        await Assert.That(MdDivider.Classes("horizontal", inset: true)).DoesNotContain("w-full");
        await Assert.That(MdLoadingIndicator.NormalizeVariant("star")).IsEqualTo("star");

        using var surfView = TestRenderer.Render(new MdSurface
        {
            Tone = MdSurface.Tones.High,
            Elevation = 2,
            Outlined = true,
            Expand = true,
            ChildContent = new Slot("Surface body"),
        });
        var surfEl = surfView.Find("[data-slot=md-surface]");
        await Assert.That(surfEl.GetAttribute("data-tone")).IsEqualTo("high");
        await Assert.That(surfEl.GetAttribute("data-elevation")).IsEqualTo("2");
        await Assert.That(surfEl.GetAttribute("data-expand")).IsEqualTo("true");
        surfView.Dispose();

        using var gridView = TestRenderer.Render(new MdGrid
        {
            Cols = 1,
            Md = 12,
            Gap = MdGrid.Gaps.Lg,
            ChildContent = new Slot(() => Spread(
                new MdGridItem { Full = true, ChildContent = new Slot("Header") },
                new MdGridItem { MdColSpan = 8, ChildContent = new Slot("Main") })),
        });
        await Assert.That(gridView.Find("[data-slot=md-grid]").GetAttribute("data-cols")).IsEqualTo("1");
        await Assert.That(gridView.FindAll("[data-slot=md-grid-item]").Count).IsEqualTo(2);
        gridView.Dispose();

        using var progView = TestRenderer.Render(new MdProgress
        {
            Shape = MdProgress.Shapes.Circular,
            Variant = MdProgress.Variants.Wavy,
            Value = 50,
            Thickness = 8,
            ChildContent = new Slot("50"),
        });
        await Assert.That(progView.Find("[data-slot=md-progress]").GetAttribute("aria-valuenow")).IsEqualTo("50");
        await Assert.That(progView.Find("[data-slot=md-progress-content]").Text).IsEqualTo("50");
        await Assert.That(MdProgress.ClampThickness(20)).IsEqualTo(12);
        progView.Dispose();

        var cardClicked = false;
        using var ccView = TestRenderer.Render(new MdClickableCard
        {
            Variant = MdCard.Variants.Outlined,
            OnClick = () => cardClicked = true,
            ChildContent = new Slot("Click me"),
        });
        var ccBtn = ccView.Find("button[data-slot=md-clickable-card]");
        ccView.Click(ccBtn);
        await Assert.That(cardClicked).IsTrue();
        ccView.Dispose();

        using var ccLinkView = TestRenderer.Render(new MdClickableCard
        {
            Href = "/themes",
            ChildContent = new Slot("Go"),
        });
        await Assert.That(ccLinkView.Find("a[data-slot=md-clickable-card]").GetAttribute("href")).IsEqualTo("/themes");
        ccLinkView.Dispose();

        var navSig = new Signal<string>("style");
        using var fnavView = TestRenderer.Render(new MdFloatingNavBar
        {
            Value = navSig,
            Tone = MdFloatingNavBar.Tones.Vibrant,
            LabelMode = MdFloatingNavBar.LabelModes.Always,
            ActiveIconOnly = true,
            MobileOnly = true,
            ChildContent = new Slot(() => Spread(
                new MdFloatingNavBarItem { Value = "style", Label = "Style" },
                new MdFloatingNavBarItem { Value = "colour", Label = "Colour" })),
            Companion = new Slot("Search"),
        });
        await Assert.That(fnavView.Find("[data-slot=md-floating-nav]").GetAttribute("data-tone")).IsEqualTo("vibrant");
        await Assert.That(fnavView.Find("[data-slot=md-floating-nav-companion]").Text).IsEqualTo("Search");
        fnavView.Click(fnavView.Find("[data-value=colour]"));
        await Assert.That(navSig.Value).IsEqualTo("colour");
        fnavView.Dispose();

        var busyClicks = 0;
        using var loadBtnView = TestRenderer.Render(new MdButton
        {
            Loading = true,
            LoadingIndicator = MdButton.LoadingIndicators.Wavy,
            OnClick = () => busyClicks++,
            ChildContent = new Slot("Save"),
        });
        var loadBtn = loadBtnView.Find("[data-slot=md-button]");
        await Assert.That(loadBtn.GetAttribute("aria-busy")).IsEqualTo("true");
        await Assert.That(loadBtnView.Find("[data-slot=md-button-loader]")).IsNotNull();
        loadBtnView.Click(loadBtn);
        await Assert.That(busyClicks).IsEqualTo(0);
        loadBtnView.Dispose();

        using var linkBtnView = TestRenderer.Render(new MdButton
        {
            Href = "/themes",
            FullWidth = true,
            ChildContent = new Slot("Themes"),
        });
        var linkBtn = linkBtnView.Find("a[data-slot=md-button]");
        await Assert.That(linkBtn.GetAttribute("href")).IsEqualTo("/themes");
        await Assert.That(linkBtn.GetAttribute("class")).Contains("w-full");
        linkBtnView.Dispose();

        var tfVal = new Signal<string>("hello");
        using var tfView = TestRenderer.Render(new MdTextField
        {
            Value = tfVal,
            Clearable = true,
            ShowCounter = true,
            MaxLength = 20,
            Required = true,
            Label = "Title",
        });
        await Assert.That(tfView.Find("[data-slot=md-text-field-counter]").Text).IsEqualTo("5/20");
        tfView.Click(tfView.Find("[data-slot=md-text-field-clear]"));
        await Assert.That(tfVal.Value).IsEqualTo("");
        tfView.Dispose();

        using var slView = TestRenderer.Render(new MdSlider
        {
            Min = 0,
            Max = 100,
            Step = 20,
            Discrete = true,
            Centered = true,
            Size = MdSlider.Sizes.Lg,
            Orientation = MdSlider.Orientations.Horizontal,
        });
        var slRoot = slView.Find("[data-slot=md-slider]");
        await Assert.That(slRoot.GetAttribute("data-size")).IsEqualTo("lg");
        await Assert.That(slRoot.GetAttribute("data-discrete")).IsEqualTo("true");
        await Assert.That(slRoot.GetAttribute("data-centered")).IsEqualTo("true");
        await Assert.That(MdSlider.ComputeTicks(0, 100, 20).Length).IsEqualTo(6);
        slView.Dispose();

        using var autoGridView = TestRenderer.Render(new MdGrid
        {
            AutoFit = true,
            MinChildWidth = "180px",
            Justify = MdGrid.Justifications.Center,
            ChildContent = new Slot(() => Spread(
                new MdGridItem { XlColSpan = 4, ChildContent = new Slot("A") })),
        });
        var ag = autoGridView.Find("[data-slot=md-grid]");
        await Assert.That(ag.GetAttribute("data-auto-fit")).IsEqualTo("true");
        await Assert.That(ag.GetAttribute("style")).Contains("180px");
        await Assert.That(ag.GetAttribute("class")).Contains("justify-items-center");
        autoGridView.Dispose();
    }
}
