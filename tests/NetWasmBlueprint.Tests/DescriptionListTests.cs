using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class DescriptionListTests
{
    [Test]
    public async Task DefaultDescriptionListRendersSemanticDlDtDdAndNormalizesUnknownProps()
    {
        using var view = TestRenderer.Render(new DescriptionList
        {
            Orientation = "diagonal",
            Variant = "unknown",
            Columns = 9,
            ChildContent = new Slot(() => new DescriptionListItem
            {
                ChildContent = new Slot(() => Spread(
                    new DescriptionListTerm { ChildContent = new Slot("License") },
                    new DescriptionListDetails { ChildContent = new Slot("MIT") })),
            }),
        });

        var list = view.Find("[data-slot=description-list]");
        var item = view.Find("[data-slot=description-list-item]");
        var term = view.Find("[data-slot=description-list-term]");
        var details = view.Find("[data-slot=description-list-details]");

        await Assert.That(list.Tag).IsEqualTo("dl");
        await Assert.That(list.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(list.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(list.GetAttribute("data-columns")).IsEqualTo("1");
        await Assert.That(list.GetAttribute("class")).Contains("divide-y");

        await Assert.That(item.Tag).IsEqualTo("div");
        await Assert.That(item.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(item.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(item.GetAttribute("class")).Contains("flex-col");

        await Assert.That(term.Tag).IsEqualTo("dt");
        await Assert.That(term.Text).IsEqualTo("License");
        await Assert.That(term.GetAttribute("class")).Contains("text-muted-foreground");

        await Assert.That(details.Tag).IsEqualTo("dd");
        await Assert.That(details.Text).IsEqualTo("MIT");
        await Assert.That(details.GetAttribute("class")).Contains("text-foreground");
    }

    [Test]
    public async Task OrientationVariantAndColumnCombinationsEmitExpectedClasses()
    {
        var cases = new (string Orientation, string Variant, int Columns, string ListClass, string ItemClass)[]
        {
            ("vertical", "default", 1, "divide-y", "flex-col"),
            ("horizontal", "striped", 1, "bg-muted/40", "sm:grid-cols-3"),
            ("horizontal", "bordered", 1, "border-border", "px-4"),
            ("vertical", "default", 2, "sm:grid-cols-2", "border-t"),
            ("horizontal", "bordered", 2, "sm:grid-cols-2", "bg-card"),
            ("vertical", "striped", 3, "lg:grid-cols-3", "rounded-md"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new DescriptionList
            {
                Orientation = item.Orientation,
                Variant = item.Variant,
                Columns = item.Columns,
                ChildContent = new Slot(() => new DescriptionListItem
                {
                    ChildContent = new Slot(() => Spread(
                        new DescriptionListTerm { ChildContent = new Slot("Key") },
                        new DescriptionListDetails { ChildContent = new Slot("Value") })),
                }),
            });

            var list = view.Find("[data-slot=description-list]");
            var entry = view.Find("[data-slot=description-list-item]");

            await Assert.That(list.GetAttribute("data-orientation")).IsEqualTo(item.Orientation);
            await Assert.That(list.GetAttribute("data-variant")).IsEqualTo(item.Variant);
            await Assert.That(list.GetAttribute("data-columns")).IsEqualTo(item.Columns.ToString());
            await Assert.That(list.GetAttribute("class")).Contains(item.ListClass);
            await Assert.That(entry.GetAttribute("data-orientation")).IsEqualTo(item.Orientation);
            await Assert.That(entry.GetAttribute("data-variant")).IsEqualTo(item.Variant);
            await Assert.That(entry.GetAttribute("class")).Contains(item.ItemClass);
        }
    }

    [Test]
    public async Task CallerAttributesAndClassesForwardToAllParts()
    {
        using var view = TestRenderer.Render(new DescriptionList
        {
            Attributes = [Class("max-w-xl"), Attr("data-testid", "meta-dl"), Attr("aria-label", "Metadata")],
            ChildContent = new Slot(() => new DescriptionListItem
            {
                Attributes = [Class("bg-accent/10"), Attr("data-testid", "meta-item")],
                ChildContent = new Slot(() => Spread(
                    new DescriptionListTerm
                    {
                        Attributes = [Class("uppercase"), Attr("data-testid", "meta-term")],
                        ChildContent = new Slot("Region"),
                    },
                    new DescriptionListDetails
                    {
                        Attributes = [Class("font-mono"), Attr("data-testid", "meta-details")],
                        ChildContent = new Slot("eu-central-1"),
                    })),
            }),
        });

        var list = view.Find("[data-testid=meta-dl]");
        var item = view.Find("[data-testid=meta-item]");
        var term = view.Find("[data-testid=meta-term]");
        var details = view.Find("[data-testid=meta-details]");

        await Assert.That(list.GetAttribute("aria-label")).IsEqualTo("Metadata");
        await Assert.That(list.GetAttribute("class")).Contains("max-w-xl");
        await Assert.That(list.GetAttribute("class")).Contains("w-full");
        await Assert.That(item.GetAttribute("class")).Contains("bg-accent/10");
        await Assert.That(item.GetAttribute("class")).Contains("flex-col");
        await Assert.That(term.GetAttribute("class")).Contains("uppercase");
        await Assert.That(term.GetAttribute("class")).Contains("font-medium");
        await Assert.That(details.GetAttribute("class")).Contains("font-mono");
        await Assert.That(details.GetAttribute("class")).Contains("text-foreground");
    }

    [Test]
    public async Task StandaloneItemWorksWithoutParentContext()
    {
        using var view = TestRenderer.Render(new DescriptionListItem
        {
            ChildContent = new Slot(() => Spread(
                new DescriptionListTerm { ChildContent = new Slot("Standalone") },
                new DescriptionListDetails { ChildContent = new Slot("OK") })),
        });

        var item = view.Find("[data-slot=description-list-item]");
        await Assert.That(item.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(item.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(view.Find("[data-slot=description-list-term]").Text).IsEqualTo("Standalone");
        await Assert.That(view.Find("[data-slot=description-list-details]").Text).IsEqualTo("OK");
    }

    [Test]
    public async Task ReactiveParentPropsPropagateToChildItemsWithoutRemounting()
    {
        var orientation = new Signal<string>("vertical");
        var variant = new Signal<string>("default");
        var columns = new Signal<int>(1);

        using var view = TestRenderer.Render(new DescriptionList
        {
            Orientation = orientation,
            Variant = variant,
            Columns = columns,
            ChildContent = new Slot(() => Spread(
                new DescriptionListItem
                {
                    ChildContent = new Slot(() => Spread(
                        new DescriptionListTerm { ChildContent = new Slot("Service") },
                        new DescriptionListDetails { ChildContent = new Slot("Registry") })),
                },
                new DescriptionListItem
                {
                    ChildContent = new Slot(() => Spread(
                        new DescriptionListTerm { ChildContent = new Slot("Uptime") },
                        new DescriptionListDetails { ChildContent = new Slot("99.98%") })),
                })),
        });

        var list = view.Find("[data-slot=description-list]");
        var items = view.FindAll("[data-slot=description-list-item]");
        await Assert.That(items.Count).IsEqualTo(2);
        await Assert.That(items[0].GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(items[1].GetAttribute("data-variant")).IsEqualTo("default");

        orientation.Value = "horizontal";
        variant.Value = "bordered";
        columns.Value = 2;

        await Assert.That(list.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(list.GetAttribute("data-variant")).IsEqualTo("bordered");
        await Assert.That(list.GetAttribute("data-columns")).IsEqualTo("2");
        await Assert.That(list.GetAttribute("class")).Contains("sm:grid-cols-2");

        foreach (var item in items)
        {
            await Assert.That(item.GetAttribute("data-orientation")).IsEqualTo("horizontal");
            await Assert.That(item.GetAttribute("data-variant")).IsEqualTo("bordered");
            await Assert.That(item.GetAttribute("class")).Contains("sm:grid-cols-3");
            await Assert.That(item.GetAttribute("class")).Contains("bg-card");
        }
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        using var view = TestRenderer.Render(new ToggleHost(visible, () => new DescriptionList
        {
            Orientation = "horizontal",
            Variant = "striped",
            ChildContent = new Slot(() => new DescriptionListItem
            {
                ChildContent = new Slot(() => Spread(
                    new DescriptionListTerm { ChildContent = new Slot("Key") },
                    new DescriptionListDetails { ChildContent = new Slot("Value") })),
            }),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=description-list]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=description-list-details]").Text).IsEqualTo("Value");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=description-list]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
