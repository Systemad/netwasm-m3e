using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class ItemTests
{
    [Test]
    public async Task DefaultItemRendersDivAndNormalizesUnknownVariantSizeAndAsChild()
    {
        using var view = TestRenderer.Render(new Item
        {
            Variant = "unknown-variant",
            Size = "unknown-size",
            AsChild = "section",
            ChildContent = new Slot(() => new ItemContent
            {
                ChildContent = new Slot(() => new ItemTitle { ChildContent = new Slot("Readme.md") }),
            }),
        });

        var root = view.Find("[data-slot=item]");
        var cls = root.GetAttribute("class") ?? "";

        await Assert.That(root.Tag).IsEqualTo("div");
        await Assert.That(root.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("data-interactive")).IsNull();
        await Assert.That(root.GetAttribute("role")).IsNull();
        await Assert.That(cls).Contains("px-4");
        await Assert.That(cls).Contains("py-3");
        await Assert.That(cls).DoesNotContain("hover:bg-accent");
        await Assert.That(view.Find("[data-slot=item-title]").Text).IsEqualTo("Readme.md");
    }

    [Test]
    public async Task VariantSizeAndInteractiveCombinationsEmitExpectedClasses()
    {
        var cases = new (string Variant, string Size, bool Interactive, string ExpectedClass, string? HoverClass)[]
        {
            ("default", "default", false, "px-4 py-3", null),
            ("default", "sm", true, "px-3 py-2 text-sm", "hover:bg-accent"),
            ("outline", "default", false, "border border-border bg-background", null),
            ("outline", "sm", true, "border border-border bg-background", "hover:bg-accent"),
            ("muted", "default", false, "bg-muted", null),
            ("muted", "sm", true, "bg-muted", "hover:bg-muted/80"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new Item
            {
                Variant = item.Variant,
                Size = item.Size,
                Interactive = item.Interactive,
                ChildContent = new Slot("Row"),
            });

            var root = view.Find("[data-slot=item]");
            var cls = root.GetAttribute("class") ?? "";

            await Assert.That(root.GetAttribute("data-variant")).IsEqualTo(item.Variant);
            await Assert.That(root.GetAttribute("data-size")).IsEqualTo(item.Size);
            await Assert.That(cls).Contains(item.ExpectedClass);

            if (item.Interactive)
            {
                await Assert.That(root.GetAttribute("data-interactive")).IsEqualTo("true");
                await Assert.That(cls).Contains("transition-colors");
                await Assert.That(cls).Contains(item.HoverClass!);
            }
            else
            {
                await Assert.That(root.GetAttribute("data-interactive")).IsNull();
                await Assert.That(cls).DoesNotContain("transition-colors");
            }
        }
    }

    [Test]
    public async Task PolymorphicAsChildRendersNativeAnchorAndButtonElements()
    {
        var href = new Signal<string?>("/docs/item");
        var clicks = 0;

        using var anchorView = TestRenderer.Render(new Item
        {
            AsChild = "A",
            Href = href,
            Variant = "outline",
            Attributes = [Attr("data-testid", "anchor-item"), Class("ring-1")],
            ChildContent = new Slot("Go to docs"),
        });

        var anchor = anchorView.Find("[data-testid=anchor-item]");
        await Assert.That(anchor.Tag).IsEqualTo("a");
        await Assert.That(anchor.GetAttribute("data-slot")).IsEqualTo("item");
        await Assert.That(anchor.GetAttribute("data-interactive")).IsEqualTo("true");
        await Assert.That(anchor.GetAttribute("href")).IsEqualTo("/docs/item");
        await Assert.That(anchor.GetAttribute("class")).Contains("hover:bg-accent");
        await Assert.That(anchor.GetAttribute("class")).Contains("ring-1");

        href.Value = "/docs/updated";
        await Assert.That(anchor.GetAttribute("href")).IsEqualTo("/docs/updated");

        href.Value = "   ";
        await Assert.That(anchor.GetAttribute("href")).IsNull();
        anchorView.Dispose();

        using var buttonView = TestRenderer.Render(new Item
        {
            AsChild = "BUTTON",
            Variant = "muted",
            Attributes = [Attr("data-testid", "button-item"), On("click", () => clicks++)],
            ChildContent = new Slot("Select row"),
        });

        var button = buttonView.Find("[data-testid=button-item]");
        await Assert.That(button.Tag).IsEqualTo("button");
        await Assert.That(button.GetAttribute("type")).IsEqualTo("button");
        await Assert.That(button.GetAttribute("data-interactive")).IsEqualTo("true");
        await Assert.That(button.GetAttribute("class")).Contains("hover:bg-muted/80");

        buttonView.Dispatch(button, new DomEvent("click"));
        await Assert.That(clicks).IsEqualTo(1);
    }

    [Test]
    public async Task ItemGroupPropagatesListItemRoleToDivItemsAndRendersSeparator()
    {
        using var view = TestRenderer.Render(new ItemGroup
        {
            Attributes = [Attr("data-testid", "group"), Class("max-w-md")],
            ChildContent = new Slot(() => Spread(
                new Item { Attributes = [Attr("data-testid", "div-item")], ChildContent = new Slot("Static") },
                new ItemSeparator { Attributes = [Attr("data-testid", "sep"), Class("my-2")] },
                new Item { AsChild = "a", Href = "/report", Attributes = [Attr("data-testid", "link-item")], ChildContent = new Slot("Link") },
                new Item { AsChild = "button", Attributes = [Attr("data-testid", "btn-item")], ChildContent = new Slot("Button") })),
        });

        var group = view.Find("[data-testid=group]");
        var divItem = view.Find("[data-testid=div-item]");
        var sep = view.Find("[data-testid=sep]");
        var linkItem = view.Find("[data-testid=link-item]");
        var btnItem = view.Find("[data-testid=btn-item]");

        await Assert.That(group.GetAttribute("data-slot")).IsEqualTo("item-group");
        await Assert.That(group.GetAttribute("role")).IsEqualTo("list");
        await Assert.That(group.GetAttribute("class")).Contains("max-w-md");

        await Assert.That(divItem.GetAttribute("role")).IsEqualTo("listitem");
        await Assert.That(linkItem.GetAttribute("role")).IsNull();
        await Assert.That(btnItem.GetAttribute("role")).IsNull();

        await Assert.That(sep.GetAttribute("data-slot")).IsEqualTo("item-separator");
        await Assert.That(sep.GetAttribute("role")).IsEqualTo("presentation");
        await Assert.That(sep.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(sep.GetAttribute("class")).Contains("bg-border");
        await Assert.That(sep.GetAttribute("class")).Contains("my-2");
    }

    [Test]
    public async Task AllSubComponentsRenderExpectedSlotsVariantsAndForwardedAttributes()
    {
        var mediaVariant = new Signal<string>("icon");

        using var view = TestRenderer.Render(new Item
        {
            Variant = "outline",
            ChildContent = new Slot(() => Spread(
                new ItemHeader { Attributes = [Class("text-xs")], ChildContent = new Slot("Header") },
                new ItemMedia { Variant = mediaVariant, Attributes = [Class("shadow-xs")], ChildContent = new Slot("M") },
                new ItemContent
                {
                    Attributes = [Class("gap-2")],
                    ChildContent = new Slot(() => Spread(
                        new ItemTitle { Attributes = [Class("tracking-tight")], ChildContent = new Slot("Title") },
                        new ItemDescription { Attributes = [Class("text-xs")], ChildContent = new Slot("Description") })),
                },
                new ItemActions { Attributes = [Class("gap-1")], ChildContent = new Slot(() => Button("Act")) },
                new ItemFooter { Attributes = [Class("pt-1")], ChildContent = new Slot("Footer") })),
        });

        var header = view.Find("[data-slot=item-header]");
        var media = view.Find("[data-slot=item-media]");
        var content = view.Find("[data-slot=item-content]");
        var title = view.Find("[data-slot=item-title]");
        var description = view.Find("[data-slot=item-description]");
        var actions = view.Find("[data-slot=item-actions]");
        var footer = view.Find("[data-slot=item-footer]");

        await Assert.That(header.GetAttribute("class")).Contains("basis-full");
        await Assert.That(header.GetAttribute("class")).Contains("text-xs");
        await Assert.That(media.GetAttribute("data-variant")).IsEqualTo("icon");
        await Assert.That(media.GetAttribute("class")).Contains("size-8");
        await Assert.That(media.GetAttribute("class")).Contains("shadow-xs");
        await Assert.That(content.GetAttribute("class")).Contains("flex-1");
        await Assert.That(title.GetAttribute("class")).Contains("font-medium");
        await Assert.That(description.GetAttribute("class")).Contains("line-clamp-2");
        await Assert.That(actions.GetAttribute("class")).Contains("ms-auto");
        await Assert.That(footer.GetAttribute("class")).Contains("basis-full");

        mediaVariant.Value = "image";
        await Assert.That(media.GetAttribute("data-variant")).IsEqualTo("image");
        await Assert.That(media.GetAttribute("class")).Contains("size-10");
        await Assert.That(media.GetAttribute("class")).Contains("overflow-hidden");

        mediaVariant.Value = "unknown";
        await Assert.That(media.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(media.GetAttribute("class")).DoesNotContain("size-10");
    }

    [Test]
    public async Task ReactiveVariantSizeAndInteractiveUpdateWithoutRemount()
    {
        var variant = new Signal<string>("default");
        var size = new Signal<string>("default");
        var interactive = new Signal<bool>(false);

        using var view = TestRenderer.Render(new Item
        {
            Variant = variant,
            Size = size,
            Interactive = interactive,
            Attributes = [Class("custom-marker")],
            ChildContent = new Slot("Reactive row"),
        });

        var root = view.Find("[data-slot=item]");
        await Assert.That(root.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("class")).Contains("custom-marker");

        variant.Value = "outline";
        size.Value = "sm";
        interactive.Value = true;

        await Assert.That(root.GetAttribute("data-variant")).IsEqualTo("outline");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("sm");
        await Assert.That(root.GetAttribute("data-interactive")).IsEqualTo("true");
        await Assert.That(root.GetAttribute("class")).Contains("border-border");
        await Assert.That(root.GetAttribute("class")).Contains("px-3 py-2");
        await Assert.That(root.GetAttribute("class")).Contains("hover:bg-accent");
        await Assert.That(root.GetAttribute("class")).Contains("custom-marker");
    }

    [Test]
    public async Task SupportsTwentyMountUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var label = new Signal<string>("Row 0");

        using var view = TestRenderer.Render(new Host(() => Div(When(
            () => visible.Value,
            () => new ItemGroup
            {
                ChildContent = new Slot(() => Spread(
                    new Item
                    {
                        Variant = "outline",
                        ChildContent = new Slot(() => Spread(
                            new ItemMedia { Variant = "icon", ChildContent = new Slot("I") },
                            new ItemContent
                            {
                                ChildContent = new Slot(() => new ItemTitle
                                {
                                    ChildContent = new Slot(() => Text(() => label.Value)),
                                }),
                            },
                            new ItemActions { ChildContent = new Slot(() => Button("Go")) })),
                    },
                    new ItemSeparator())),
            }.Render()))));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=item-group]").Count).IsEqualTo(0);

            label.Value = $"Row {i}";
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=item]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=item-separator]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=item-title]").Text).IsEqualTo($"Row {i}");
        }
    }

    private sealed class Host(Func<Node> build) : Component
    {
        protected override Node Build() => build();
    }
}
