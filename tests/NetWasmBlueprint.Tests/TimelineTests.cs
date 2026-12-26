using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class TimelineTests
{
    [Test]
    public async Task DefaultTimelineRendersAllNineSemanticPartsAndNormalizesUnknownProps()
    {
        using var view = TestRenderer.Render(new Timeline
        {
            Variant = "unknown-variant",
            Size = "giant",
            ChildContent = new Slot(() => new TimelineItem
            {
                Status = "unknown-status",
                ChildContent = new Slot(() => Spread(
                    new TimelineConnector { Style = "wavy", Color = "rainbow" },
                    new TimelineIcon { Color = "rainbow", Variant = "glass" },
                    new TimelineContent
                    {
                        ChildContent = new Slot(() => Spread(
                            new TimelineHeader
                            {
                                ChildContent = new Slot(() => Spread(
                                    new TimelineTitle { ChildContent = new Slot("Project Kickoff") },
                                    new TimelineTime { DateTime = "2026-03-14", ChildContent = new Slot("Mar 14, 2026") })),
                            },
                            new TimelineDescription { ChildContent = new Slot("Initial repository created.") })),
                    })),
            }),
        });

        var timeline = view.Find("[data-slot=timeline]");
        var item = view.Find("[data-slot=timeline-item]");
        var connector = view.Find("[data-slot=timeline-connector]");
        var icon = view.Find("[data-slot=timeline-icon]");
        var content = view.Find("[data-slot=timeline-content]");
        var header = view.Find("[data-slot=timeline-header]");
        var title = view.Find("[data-slot=timeline-title]");
        var time = view.Find("[data-slot=timeline-time]");
        var description = view.Find("[data-slot=timeline-description]");

        await Assert.That(timeline.Tag).IsEqualTo("ol");
        await Assert.That(timeline.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(timeline.GetAttribute("data-size")).IsEqualTo("default");

        await Assert.That(item.Tag).IsEqualTo("li");
        await Assert.That(item.GetAttribute("data-state")).IsEqualTo("default");
        await Assert.That(item.GetAttribute("class")).Contains("ps-12");

        await Assert.That(connector.Tag).IsEqualTo("div");
        await Assert.That(connector.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(connector.GetAttribute("data-style")).IsEqualTo("solid");
        await Assert.That(connector.GetAttribute("data-color")).IsEqualTo("default");
        await Assert.That(connector.GetAttribute("class")).Contains("start-[15px]");

        await Assert.That(icon.Tag).IsEqualTo("div");
        await Assert.That(icon.GetAttribute("data-color")).IsEqualTo("default");
        await Assert.That(icon.GetAttribute("data-variant")).IsEqualTo("solid");
        await Assert.That(icon.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(icon.GetAttribute("class")).Contains("start-0");
        // Fallback indicator dot rendered when ChildContent is null
        await Assert.That(icon.FindAll("span").Count).IsEqualTo(1);

        await Assert.That(content.Tag).IsEqualTo("div");
        await Assert.That(header.Tag).IsEqualTo("div");

        await Assert.That(title.Tag).IsEqualTo("h3");
        await Assert.That(title.Text).IsEqualTo("Project Kickoff");

        await Assert.That(time.Tag).IsEqualTo("time");
        await Assert.That(time.GetAttribute("datetime")).IsEqualTo("2026-03-14");
        await Assert.That(time.Text).IsEqualTo("Mar 14, 2026");

        await Assert.That(description.Tag).IsEqualTo("p");
        await Assert.That(description.Text).IsEqualTo("Initial repository created.");
    }

    [Test]
    public async Task IconSemanticColorsVariantsAndConnectorStylesEmitExpectedLogicalClasses()
    {
        var colorCases = new (string Color, string Variant, string ExpectedClass)[]
        {
            ("default", "solid", "border-border"),
            ("primary", "solid", "bg-primary"),
            ("secondary", "solid", "bg-secondary"),
            ("destructive", "solid", "bg-destructive"),
            ("muted", "solid", "bg-muted"),
            ("primary", "outline", "text-primary"),
            ("destructive", "outline", "text-destructive"),
        };

        foreach (var item in colorCases)
        {
            using var view = TestRenderer.Render(new TimelineIcon
            {
                Color = item.Color,
                Variant = item.Variant,
                ChildContent = new Slot(() => Span(Attr("data-testid", "glyph"), "*")),
            });

            var icon = view.Find("[data-slot=timeline-icon]");
            await Assert.That(icon.GetAttribute("data-color")).IsEqualTo(item.Color);
            await Assert.That(icon.GetAttribute("data-variant")).IsEqualTo(item.Variant);
            await Assert.That(icon.GetAttribute("class")).Contains(item.ExpectedClass);
            await Assert.That(view.Find("[data-testid=glyph]").Text).IsEqualTo("*");
        }

        var styleCases = new (string Style, string Color, string ExpectedClass)[]
        {
            ("solid", "primary", "bg-primary"),
            ("dashed", "destructive", "border-s-2"),
            ("dotted", "muted", "border-dotted"),
        };

        foreach (var item in styleCases)
        {
            using var view = TestRenderer.Render(new TimelineConnector
            {
                Style = item.Style,
                Color = item.Color,
            });

            var connector = view.Find("[data-slot=timeline-connector]");
            var cls = connector.GetAttribute("class") ?? "";
            await Assert.That(connector.GetAttribute("data-style")).IsEqualTo(item.Style);
            await Assert.That(connector.GetAttribute("data-color")).IsEqualTo(item.Color);
            await Assert.That(cls).Contains(item.ExpectedClass);
            await Assert.That(cls).DoesNotContain("border-l-");
            await Assert.That(cls).DoesNotContain("left-");
        }
    }

    [Test]
    public async Task ReactiveVariantAndSizePropagateToDescendantsAndSupportExplicitIconSizeOverride()
    {
        var variant = new Signal<string>("default");
        var size = new Signal<string>("default");

        using var view = TestRenderer.Render(new Timeline
        {
            Variant = variant,
            Size = size,
            ChildContent = new Slot(() => Spread(
                new TimelineItem
                {
                    Status = "completed",
                    ChildContent = new Slot(() => Spread(
                        new TimelineConnector(),
                        new TimelineIcon { Color = "primary" },
                        new TimelineContent { ChildContent = new Slot("First") })),
                },
                new TimelineItem
                {
                    Status = "active",
                    ChildContent = new Slot(() => Spread(
                        new TimelineIcon { Color = "secondary", Size = "lg" },
                        new TimelineContent { ChildContent = new Slot("Second") })),
                })),
        });

        var timeline = view.Find("[data-slot=timeline]");
        var items = view.FindAll("[data-slot=timeline-item]");
        var connector = view.Find("[data-slot=timeline-connector]");
        var icons = view.FindAll("[data-slot=timeline-icon]");

        await Assert.That(items[0].GetAttribute("data-state")).IsEqualTo("completed");
        await Assert.That(items[0].GetAttribute("class")).Contains("ps-12");
        await Assert.That(icons[0].GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(icons[1].GetAttribute("data-size")).IsEqualTo("lg");

        variant.Value = "bordered";
        size.Value = "sm";

        await Assert.That(timeline.GetAttribute("data-variant")).IsEqualTo("bordered");
        await Assert.That(timeline.GetAttribute("class")).Contains("bg-card");
        await Assert.That(items[0].GetAttribute("class")).Contains("ps-9");
        await Assert.That(connector.GetAttribute("class")).Contains("start-[11px]");
        await Assert.That(icons[0].GetAttribute("data-size")).IsEqualTo("sm");
        await Assert.That(icons[0].GetAttribute("class")).Contains("size-6");
        // Explicit Size="lg" override on second icon stays lg
        await Assert.That(icons[1].GetAttribute("data-size")).IsEqualTo("lg");

        variant.Value = "compact";
        size.Value = "lg";

        await Assert.That(timeline.GetAttribute("data-variant")).IsEqualTo("compact");
        await Assert.That(items[0].GetAttribute("class")).Contains("ps-14");
        await Assert.That(items[0].GetAttribute("class")).Contains("pb-4");
        await Assert.That(connector.GetAttribute("class")).Contains("start-[19px]");
        await Assert.That(icons[0].GetAttribute("data-size")).IsEqualTo("lg");
    }

    [Test]
    public async Task CallerAttributesAndClassesForwardToAllNineParts()
    {
        using var view = TestRenderer.Render(new Timeline
        {
            Attributes = [Attr("data-testid", "tl-root"), Attr("aria-label", "Release history"), Class("max-w-xl")],
            ChildContent = new Slot(() => new TimelineItem
            {
                Attributes = [Attr("data-testid", "tl-item"), Class("item-extra")],
                ChildContent = new Slot(() => Spread(
                    new TimelineConnector { Attributes = [Attr("data-testid", "tl-conn"), Class("conn-extra")] },
                    new TimelineIcon { Attributes = [Attr("data-testid", "tl-icon"), Class("icon-extra")] },
                    new TimelineContent
                    {
                        Attributes = [Attr("data-testid", "tl-content"), Class("content-extra")],
                        ChildContent = new Slot(() => Spread(
                            new TimelineHeader
                            {
                                Attributes = [Attr("data-testid", "tl-header"), Class("header-extra")],
                                ChildContent = new Slot(() => Spread(
                                    new TimelineTitle
                                    {
                                        Attributes = [Attr("data-testid", "tl-title"), Class("title-extra")],
                                        ChildContent = new Slot("Deployed"),
                                    },
                                    new TimelineTime
                                    {
                                        Attributes = [Attr("data-testid", "tl-time"), Class("time-extra")],
                                        ChildContent = new Slot("Just now"),
                                    })),
                            },
                            new TimelineDescription
                            {
                                Attributes = [Attr("data-testid", "tl-desc"), Class("desc-extra")],
                                ChildContent = new Slot("All checks green."),
                            })),
                    })),
            }),
        });

        await Assert.That(view.Find("[data-testid=tl-root]").GetAttribute("aria-label")).IsEqualTo("Release history");
        await Assert.That(view.Find("[data-testid=tl-root]").GetAttribute("class")).Contains("max-w-xl");
        await Assert.That(view.Find("[data-testid=tl-item]").GetAttribute("class")).Contains("item-extra");
        await Assert.That(view.Find("[data-testid=tl-conn]").GetAttribute("class")).Contains("conn-extra");
        await Assert.That(view.Find("[data-testid=tl-icon]").GetAttribute("class")).Contains("icon-extra");
        await Assert.That(view.Find("[data-testid=tl-content]").GetAttribute("class")).Contains("content-extra");
        await Assert.That(view.Find("[data-testid=tl-header]").GetAttribute("class")).Contains("header-extra");
        await Assert.That(view.Find("[data-testid=tl-title]").GetAttribute("class")).Contains("title-extra");
        await Assert.That(view.Find("[data-testid=tl-time]").GetAttribute("class")).Contains("time-extra");
        await Assert.That(view.Find("[data-testid=tl-desc]").GetAttribute("class")).Contains("desc-extra");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new Timeline
        {
            Variant = "bordered",
            ChildContent = new Slot(() => new TimelineItem
            {
                Status = "completed",
                ChildContent = new Slot(() => Spread(
                    new TimelineConnector { Color = "primary" },
                    new TimelineIcon { Color = "primary" },
                    new TimelineContent
                    {
                        ChildContent = new Slot(() => Spread(
                            new TimelineHeader
                            {
                                ChildContent = new Slot(() => Spread(
                                    new TimelineTitle { ChildContent = new Slot("Event") },
                                    new TimelineTime { ChildContent = new Slot("Today") })),
                            },
                            new TimelineDescription { ChildContent = new Slot("Details") })),
                    })),
            }),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=timeline]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=timeline-title]").Text).IsEqualTo("Event");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=timeline]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
