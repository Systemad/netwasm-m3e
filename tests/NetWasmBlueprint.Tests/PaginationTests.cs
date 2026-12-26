using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class PaginationTests
{
    [Test]
    public async Task PaginationRendersAllSevenPartsWithSemanticElementsAndAriaAttributes()
    {
        using var view = TestRenderer.Render(new Pagination
        {
            ChildContent = new Slot(() => new PaginationContent
            {
                ChildContent = new Slot(() => Spread(
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationPrevious { Href = "#page-1" }),
                    },
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationLink
                        {
                            Href = "#page-1",
                            ChildContent = new Slot("1"),
                        }),
                    },
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationLink
                        {
                            Href = "#page-2",
                            IsActive = true,
                            ChildContent = new Slot("2"),
                        }),
                    },
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationEllipsis()),
                    },
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationNext { Href = "#page-3" }),
                    })),
            }),
        });

        var nav = view.Find("[data-slot=pagination]");
        var list = view.Find("[data-slot=pagination-content]");
        var items = view.FindAll("[data-slot=pagination-item]");
        var links = view.FindAll("[data-slot=pagination-link]");
        var prev = view.Find("[data-slot=pagination-previous]");
        var next = view.Find("[data-slot=pagination-next]");
        var ellipsis = view.Find("[data-slot=pagination-ellipsis]");

        await Assert.That(nav.Tag).IsEqualTo("nav");
        await Assert.That(nav.GetAttribute("role")).IsEqualTo("navigation");
        await Assert.That(nav.GetAttribute("aria-label")).IsEqualTo("pagination");

        await Assert.That(list.Tag).IsEqualTo("ul");
        await Assert.That(list.GetAttribute("class")).Contains("flex-row");

        await Assert.That(items.Count).IsEqualTo(5);
        await Assert.That(items[0].Tag).IsEqualTo("li");

        await Assert.That(links.Count).IsEqualTo(2);
        await Assert.That(links[0].Tag).IsEqualTo("a");
        await Assert.That(links[0].GetAttribute("href")).IsEqualTo("#page-1");
        await Assert.That(links[0].GetAttribute("aria-current")).IsNull();
        await Assert.That(links[0].GetAttribute("data-active")).IsNull();
        await Assert.That(links[0].GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(links[0].GetAttribute("data-size")).IsEqualTo("icon");
        await Assert.That(links[0].GetAttribute("class")).Contains("size-9");

        await Assert.That(links[1].Tag).IsEqualTo("a");
        await Assert.That(links[1].GetAttribute("href")).IsEqualTo("#page-2");
        await Assert.That(links[1].GetAttribute("aria-current")).IsEqualTo("page");
        await Assert.That(links[1].GetAttribute("data-active")).IsEqualTo("true");
        await Assert.That(links[1].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(links[1].GetAttribute("class")).Contains("border");
        await Assert.That(links[1].GetAttribute("class")).Contains("bg-background");

        await Assert.That(prev.Tag).IsEqualTo("a");
        await Assert.That(prev.GetAttribute("href")).IsEqualTo("#page-1");
        await Assert.That(prev.GetAttribute("aria-label")).IsEqualTo("Go to previous page");
        await Assert.That(prev.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(prev.GetAttribute("class")).Contains("sm:ps-2.5");
        await Assert.That(prev.Text).Contains("Previous");
        await Assert.That(prev.Find("svg").GetAttribute("class")).Contains("rtl:rotate-180");

        await Assert.That(next.Tag).IsEqualTo("a");
        await Assert.That(next.GetAttribute("href")).IsEqualTo("#page-3");
        await Assert.That(next.GetAttribute("aria-label")).IsEqualTo("Go to next page");
        await Assert.That(next.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(next.GetAttribute("class")).Contains("sm:pe-2.5");
        await Assert.That(next.Text).Contains("Next");
        await Assert.That(next.Find("svg").GetAttribute("class")).Contains("rtl:rotate-180");

        await Assert.That(ellipsis.Tag).IsEqualTo("span");
        await Assert.That(ellipsis.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(ellipsis.FindAll("svg").Count).IsEqualTo(1);
        await Assert.That(ellipsis.Find(".sr-only").Text).IsEqualTo("More pages");
    }

    [Test]
    public async Task ButtonModeHandlesClicksActiveStateSizesAndDisabledBlocking()
    {
        var currentPage = new Signal<int>(1);
        var prevClicks = 0;
        var nextClicks = 0;
        var pageClicks = 0;

        using var view = TestRenderer.Render(new Pagination
        {
            Attributes = [Attr("aria-label", "Results pages"), Class("my-4")],
            ChildContent = new Slot(() => new PaginationContent
            {
                ChildContent = new Slot(() => Spread(
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationPrevious
                        {
                            Label = "Back",
                            Disabled = new Prop<bool>(() => currentPage.Value <= 1),
                            OnClick = () =>
                            {
                                prevClicks++;
                                currentPage.Value--;
                            },
                            Attributes = [Attr("data-testid", "prev-btn")],
                        }),
                    },
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationLink
                        {
                            Size = "sm",
                            IsActive = new Prop<bool>(() => currentPage.Value == 1),
                            OnClick = () =>
                            {
                                pageClicks++;
                                currentPage.Value = 1;
                            },
                            Attributes = [Attr("data-testid", "page-1")],
                            ChildContent = new Slot("1"),
                        }),
                    },
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationLink
                        {
                            Size = "lg",
                            IsActive = new Prop<bool>(() => currentPage.Value == 2),
                            OnClick = () =>
                            {
                                pageClicks++;
                                currentPage.Value = 2;
                            },
                            Attributes = [Attr("data-testid", "page-2")],
                            ChildContent = new Slot("2"),
                        }),
                    },
                    new PaginationItem
                    {
                        ChildContent = new Slot(() => new PaginationNext
                        {
                            Label = "Forward",
                            Disabled = new Prop<bool>(() => currentPage.Value >= 2),
                            OnClick = () =>
                            {
                                nextClicks++;
                                currentPage.Value++;
                            },
                            Attributes = [Attr("data-testid", "next-btn")],
                        }),
                    })),
            }),
        });

        var nav = view.Find("[data-slot=pagination]");
        var prev = view.Find("[data-testid=prev-btn]");
        var page1 = view.Find("[data-testid=page-1]");
        var page2 = view.Find("[data-testid=page-2]");
        var next = view.Find("[data-testid=next-btn]");

        await Assert.That(nav.GetAttribute("aria-label")).IsEqualTo("Results pages");
        await Assert.That(nav.GetAttribute("class")).Contains("my-4");

        await Assert.That(prev.Tag).IsEqualTo("button");
        await Assert.That(prev.GetAttribute("type")).IsEqualTo("button");
        await Assert.That(prev.HasAttribute("disabled")).IsTrue();
        await Assert.That(prev.HasAttribute("data-disabled")).IsTrue();
        await Assert.That(prev.Text).Contains("Back");

        await Assert.That(page1.Tag).IsEqualTo("button");
        await Assert.That(page1.GetAttribute("data-size")).IsEqualTo("sm");
        await Assert.That(page1.GetAttribute("class")).Contains("h-8");
        await Assert.That(page1.GetAttribute("aria-current")).IsEqualTo("page");
        await Assert.That(page1.GetAttribute("data-active")).IsEqualTo("true");

        await Assert.That(page2.GetAttribute("data-size")).IsEqualTo("lg");
        await Assert.That(page2.GetAttribute("class")).Contains("h-10");
        await Assert.That(page2.GetAttribute("aria-current")).IsNull();

        await Assert.That(next.HasAttribute("disabled")).IsFalse();
        await Assert.That(next.Text).Contains("Forward");

        // Disabled previous button ignores click.
        view.Click(prev);
        await Assert.That(prevClicks).IsEqualTo(0);
        await Assert.That(currentPage.Value).IsEqualTo(1);

        // Clicking next advances to page 2 and flips active + disabled states.
        view.Click(next);
        await Assert.That(nextClicks).IsEqualTo(1);
        await Assert.That(currentPage.Value).IsEqualTo(2);
        await Assert.That(page1.GetAttribute("aria-current")).IsNull();
        await Assert.That(page2.GetAttribute("aria-current")).IsEqualTo("page");
        await Assert.That(page2.GetAttribute("data-active")).IsEqualTo("true");
        await Assert.That(prev.HasAttribute("disabled")).IsFalse();
        await Assert.That(next.HasAttribute("disabled")).IsTrue();

        // Clicking disabled next ignores click.
        view.Click(next);
        await Assert.That(nextClicks).IsEqualTo(1);

        // Clicking page 1 button returns to page 1.
        view.Click(page1);
        await Assert.That(pageClicks).IsEqualTo(1);
        await Assert.That(currentPage.Value).IsEqualTo(1);
        await Assert.That(page1.GetAttribute("data-state")).IsEqualTo("active");
    }

    [Test]
    public async Task DisabledAnchorBlocksOnClickAndSetsAriaDisabledAndTabIndex()
    {
        var clicks = 0;

        using var view = TestRenderer.Render(new PaginationLink
        {
            Href = "/pages/3",
            Disabled = true,
            Size = "unknown",
            OnClick = () => clicks++,
            Attributes = [Attr("data-testid", "disabled-link"), Class("custom-link")],
            ChildContent = new Slot("3"),
        });

        var link = view.Find("[data-testid=disabled-link]");
        await Assert.That(link.Tag).IsEqualTo("a");
        await Assert.That(link.GetAttribute("href")).IsEqualTo("/pages/3");
        await Assert.That(link.GetAttribute("aria-disabled")).IsEqualTo("true");
        await Assert.That(link.GetAttribute("tabindex")).IsEqualTo("-1");
        await Assert.That(link.HasAttribute("data-disabled")).IsTrue();
        await Assert.That(link.GetAttribute("data-size")).IsEqualTo("icon");
        await Assert.That(link.GetAttribute("class")).Contains("custom-link");

        view.Click(link);
        await Assert.That(clicks).IsEqualTo(0);
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var ellipsisLabel = new Signal<string>("More pages");

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new Pagination
        {
            ChildContent = new Slot(() => new PaginationContent
            {
                ChildContent = new Slot(() => Spread(
                    new PaginationItem { ChildContent = new Slot(() => new PaginationPrevious()) },
                    new PaginationItem { ChildContent = new Slot(() => new PaginationLink { IsActive = true, ChildContent = new Slot("1") }) },
                    new PaginationItem { ChildContent = new Slot(() => new PaginationEllipsis { Label = ellipsisLabel }) },
                    new PaginationItem { ChildContent = new Slot(() => new PaginationNext()) })),
            }),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=pagination]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=pagination-item]").Count).IsEqualTo(4);

            if (i == 10)
            {
                ellipsisLabel.Value = "Skipped pages";
                await Assert.That(view.Find("[data-slot=pagination-ellipsis] .sr-only").Text).IsEqualTo("Skipped pages");
            }

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=pagination]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Div(When(() => visible.Value, child));
    }
}
