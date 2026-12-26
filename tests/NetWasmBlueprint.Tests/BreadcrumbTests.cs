using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class BreadcrumbTests
{
    [Test]
    public async Task BreadcrumbRendersAllSevenPartsWithSemanticElementsAndAriaAttributes()
    {
        using var view = TestRenderer.Render(new Breadcrumb
        {
            ChildContent = new Slot(() => new BreadcrumbList
            {
                ChildContent = new Slot(() => Spread(
                    new BreadcrumbItem
                    {
                        ChildContent = new Slot(() => new BreadcrumbLink
                        {
                            Href = "/",
                            ChildContent = new Slot("Home"),
                        }),
                    },
                    new BreadcrumbSeparator(),
                    new BreadcrumbItem
                    {
                        ChildContent = new Slot(() => new BreadcrumbEllipsis()),
                    },
                    new BreadcrumbSeparator(),
                    new BreadcrumbItem
                    {
                        ChildContent = new Slot(() => new BreadcrumbPage
                        {
                            ChildContent = new Slot("Breadcrumb"),
                        }),
                    })),
            }),
        });

        var nav = view.Find("[data-slot=breadcrumb]");
        var list = view.Find("[data-slot=breadcrumb-list]");
        var items = view.FindAll("[data-slot=breadcrumb-item]");
        var link = view.Find("[data-slot=breadcrumb-link]");
        var page = view.Find("[data-slot=breadcrumb-page]");
        var separators = view.FindAll("[data-slot=breadcrumb-separator]");
        var ellipsis = view.Find("[data-slot=breadcrumb-ellipsis]");

        await Assert.That(nav.Tag).IsEqualTo("nav");
        await Assert.That(nav.GetAttribute("aria-label")).IsEqualTo("breadcrumb");

        await Assert.That(list.Tag).IsEqualTo("ol");
        await Assert.That(list.GetAttribute("class")).Contains("text-muted-foreground");

        await Assert.That(items.Count).IsEqualTo(3);
        await Assert.That(items[0].Tag).IsEqualTo("li");

        await Assert.That(link.Tag).IsEqualTo("a");
        await Assert.That(link.GetAttribute("href")).IsEqualTo("/");
        await Assert.That(link.Text).IsEqualTo("Home");
        await Assert.That(link.GetAttribute("class")).Contains("hover:text-foreground");

        await Assert.That(page.Tag).IsEqualTo("span");
        await Assert.That(page.GetAttribute("role")).IsEqualTo("link");
        await Assert.That(page.GetAttribute("aria-disabled")).IsEqualTo("true");
        await Assert.That(page.GetAttribute("aria-current")).IsEqualTo("page");
        await Assert.That(page.Text).IsEqualTo("Breadcrumb");

        await Assert.That(separators.Count).IsEqualTo(2);
        await Assert.That(separators[0].Tag).IsEqualTo("li");
        await Assert.That(separators[0].GetAttribute("role")).IsEqualTo("presentation");
        await Assert.That(separators[0].GetAttribute("aria-hidden")).IsEqualTo("true");
        var defaultChevron = view.Find("[data-slot=breadcrumb-separator] svg");
        await Assert.That(defaultChevron.GetAttribute("class")).Contains("rtl:rotate-180");

        await Assert.That(ellipsis.Tag).IsEqualTo("span");
        await Assert.That(ellipsis.GetAttribute("role")).IsEqualTo("presentation");
        await Assert.That(ellipsis.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(view.FindAll("[data-slot=breadcrumb-ellipsis] svg").Count).IsEqualTo(1);
        var srOnly = view.Find("[data-slot=breadcrumb-ellipsis] .sr-only");
        await Assert.That(srOnly.Text).IsEqualTo("More");
    }

    [Test]
    public async Task CustomSeparatorAndEllipsisLabelAndAttributesForwardProperly()
    {
        using var view = TestRenderer.Render(new Breadcrumb
        {
            Attributes = [Attr("aria-label", "Documentation trail"), Attr("data-testid", "custom-nav"), Class("mb-4")],
            ChildContent = new Slot(() => new BreadcrumbList
            {
                Attributes = [Attr("data-testid", "custom-list"), Class("gap-3")],
                ChildContent = new Slot(() => Spread(
                    new BreadcrumbItem
                    {
                        Attributes = [Attr("data-testid", "custom-item"), Class("uppercase")],
                        ChildContent = new Slot(() => new BreadcrumbLink
                        {
                            Href = "https://example.com/docs",
                            Attributes = [Attr("target", "_blank"), Attr("rel", "noopener"), Class("underline")],
                            ChildContent = new Slot("Docs"),
                        }),
                    },
                    new BreadcrumbSeparator
                    {
                        Attributes = [Attr("data-testid", "custom-sep"), Class("text-primary")],
                        ChildContent = new Slot("/"),
                    },
                    new BreadcrumbItem
                    {
                        ChildContent = new Slot(() => new BreadcrumbEllipsis
                        {
                            Label = "Show hidden pages",
                            Attributes = [Attr("data-testid", "custom-ellipsis"), Class("size-6")],
                        }),
                    },
                    new BreadcrumbSeparator { ChildContent = new Slot("/") },
                    new BreadcrumbItem
                    {
                        ChildContent = new Slot(() => new BreadcrumbPage
                        {
                            Attributes = [Attr("data-testid", "custom-page"), Class("font-semibold")],
                            ChildContent = new Slot("API"),
                        }),
                    })),
            }),
        });

        var nav = view.Find("[data-testid=custom-nav]");
        var list = view.Find("[data-testid=custom-list]");
        var item = view.Find("[data-testid=custom-item]");
        var link = view.Find("[data-slot=breadcrumb-link]");
        var sep = view.Find("[data-testid=custom-sep]");
        var ellipsis = view.Find("[data-testid=custom-ellipsis]");
        var page = view.Find("[data-testid=custom-page]");

        await Assert.That(nav.GetAttribute("aria-label")).IsEqualTo("Documentation trail");
        await Assert.That(nav.GetAttribute("class")).Contains("mb-4");
        await Assert.That(list.GetAttribute("class")).Contains("gap-3");
        await Assert.That(item.GetAttribute("class")).Contains("uppercase");
        await Assert.That(link.GetAttribute("href")).IsEqualTo("https://example.com/docs");
        await Assert.That(link.GetAttribute("target")).IsEqualTo("_blank");
        await Assert.That(link.GetAttribute("rel")).IsEqualTo("noopener");
        await Assert.That(link.GetAttribute("class")).Contains("underline");
        await Assert.That(sep.Text).IsEqualTo("/");
        await Assert.That(sep.GetAttribute("class")).Contains("text-primary");
        await Assert.That(view.FindAll("[data-testid=custom-sep] svg").Count).IsEqualTo(0);
        await Assert.That(ellipsis.GetAttribute("class")).Contains("size-6");
        await Assert.That(view.Find("[data-testid=custom-ellipsis] .sr-only").Text).IsEqualTo("Show hidden pages");
        await Assert.That(page.GetAttribute("class")).Contains("font-semibold");
    }

    [Test]
    public async Task ReactiveHrefEllipsisLabelAndDynamicTrailLifecycleWorkAcrossTwentyCycles()
    {
        var href = new Signal<string?>("/docs");
        var label = new Signal<string>("More");
        var showMiddle = new Signal<bool>(true);

        using var view = TestRenderer.Render(new Breadcrumb
        {
            ChildContent = new Slot(() => new BreadcrumbList
            {
                ChildContent = new Slot(() => Spread(
                    new BreadcrumbItem
                    {
                        ChildContent = new Slot(() => new BreadcrumbLink
                        {
                            Href = href,
                            ChildContent = new Slot("Docs"),
                        }),
                    },
                    When(() => showMiddle.Value, () => new BreadcrumbSeparator().Render()),
                    When(() => showMiddle.Value, () => new BreadcrumbItem
                    {
                        ChildContent = new Slot(() => new BreadcrumbEllipsis { Label = label }),
                    }.Render()),
                    new BreadcrumbSeparator(),
                    new BreadcrumbItem
                    {
                        ChildContent = new Slot(() => new BreadcrumbPage { ChildContent = new Slot("Current") }),
                    })),
            }),
        });

        var link = view.Find("[data-slot=breadcrumb-link]");
        await Assert.That(link.GetAttribute("href")).IsEqualTo("/docs");

        href.Value = "/components";
        await Assert.That(link.GetAttribute("href")).IsEqualTo("/components");

        href.Value = "   ";
        await Assert.That(link.GetAttribute("href")).IsNull();

        href.Value = "/guides";
        await Assert.That(link.GetAttribute("href")).IsEqualTo("/guides");

        label.Value = "Expanded";
        await Assert.That(view.Find("[data-slot=breadcrumb-ellipsis] .sr-only").Text).IsEqualTo("Expanded");

        for (var i = 0; i < 20; i++)
        {
            showMiddle.Value = false;
            await Assert.That(view.FindAll("[data-slot=breadcrumb-ellipsis]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=breadcrumb-separator]").Count).IsEqualTo(1);

            showMiddle.Value = true;
            await Assert.That(view.FindAll("[data-slot=breadcrumb-ellipsis]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=breadcrumb-separator]").Count).IsEqualTo(2);
        }
    }
}
