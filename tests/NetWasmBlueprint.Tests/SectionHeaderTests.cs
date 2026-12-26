using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class SectionHeaderTests
{
    [Test]
    public async Task DefaultSectionHeaderRendersH2NormalizesUnknownInputsAndOmitsOptionalSlots()
    {
        using var view = TestRenderer.Render(new SectionHeader
        {
            Title = "Recent documents",
            Size = "unknown-size",
            HeadingLevel = 99,
        });

        var root = view.Find("[data-slot=section-header]");
        var title = view.Find("[data-slot=section-header-title]");

        await Assert.That(root.Tag).IsEqualTo("div");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("data-separator")).IsNull();
        await Assert.That(root.GetAttribute("class")).DoesNotContain("border-b");
        await Assert.That(title.Tag).IsEqualTo("h2");
        await Assert.That(title.Text).IsEqualTo("Recent documents");
        await Assert.That(title.GetAttribute("class")).Contains("text-lg");
        await Assert.That(view.FindAll("[data-slot=section-header-description]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=section-header-eyebrow]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=section-header-actions]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task HeadingLevelsOneThroughSixRenderMatchingSemanticElements()
    {
        var cases = new (int Level, string ExpectedTag)[]
        {
            (1, "h1"),
            (2, "h2"),
            (3, "h3"),
            (4, "h4"),
            (5, "h5"),
            (6, "h6"),
            (0, "h2"),
            (-2, "h2"),
            (7, "h2"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new SectionHeader
            {
                Title = "Heading " + item.Level,
                HeadingLevel = item.Level,
            });

            var title = view.Find("[data-slot=section-header-title]");
            await Assert.That(title.Tag).IsEqualTo(item.ExpectedTag);
            await Assert.That(title.Text).IsEqualTo("Heading " + item.Level);
        }
    }

    [Test]
    public async Task SizeVariantsAndSeparatorEmitExpectedClassesAndAttributes()
    {
        var cases = new (string Size, string TitleClass, string DescriptionClass, string SeparatorPadding)[]
        {
            ("sm", "text-base", "text-xs", "pb-2.5"),
            ("default", "text-lg", "text-sm", "pb-3"),
            ("lg", "text-2xl", "text-base", "pb-4"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new SectionHeader
            {
                Title = "Scale " + item.Size,
                Description = "Supporting copy",
                Size = item.Size,
                Separator = true,
            });

            var root = view.Find("[data-slot=section-header]");
            var title = view.Find("[data-slot=section-header-title]");
            var description = view.Find("[data-slot=section-header-description]");

            await Assert.That(root.GetAttribute("data-size")).IsEqualTo(item.Size);
            await Assert.That(root.GetAttribute("data-separator")).IsEqualTo("true");
            await Assert.That(root.GetAttribute("class")).Contains("border-b");
            await Assert.That(root.GetAttribute("class")).Contains(item.SeparatorPadding);
            await Assert.That(title.GetAttribute("class")).Contains(item.TitleClass);
            await Assert.That(description.Tag).IsEqualTo("p");
            await Assert.That(description.GetAttribute("class")).Contains(item.DescriptionClass);
        }
    }

    [Test]
    public async Task EyebrowActionsDescriptionAndCallerAttributesRenderCorrectly()
    {
        using var view = TestRenderer.Render(new SectionHeader
        {
            Title = "Team settings",
            Description = "Manage workspace permissions and billing.",
            Eyebrow = new Slot(() => Span(Attr("data-testid", "eyebrow-badge"), Text("Workspace"))),
            Actions = new Slot(() => Span(Attr("data-testid", "action-item"), Text("Invite"))),
            Attributes = [Class("mb-6"), Attr("data-testid", "team-header"), Attr("aria-label", "Team section")],
        });

        var root = view.Find("[data-testid=team-header]");
        var eyebrow = view.Find("[data-slot=section-header-eyebrow]");
        var description = view.Find("[data-slot=section-header-description]");
        var actions = view.Find("[data-slot=section-header-actions]");

        await Assert.That(root.GetAttribute("aria-label")).IsEqualTo("Team section");
        await Assert.That(root.GetAttribute("class")).Contains("mb-6");
        await Assert.That(root.GetAttribute("class")).Contains("justify-between");
        await Assert.That(eyebrow.Text).IsEqualTo("Workspace");
        await Assert.That(description.Text).IsEqualTo("Manage workspace permissions and billing.");
        await Assert.That(actions.Text).IsEqualTo("Invite");
        await Assert.That(actions.GetAttribute("class")).Contains("shrink-0");
    }

    [Test]
    public async Task ReactivePropsUpdateTitleDescriptionHeadingLevelSizeAndSeparator()
    {
        var title = new Signal<string?>("Initial");
        var description = new Signal<string?>("   ");
        var level = new Signal<int>(2);
        var size = new Signal<string>("default");
        var separator = new Signal<bool>(false);

        using var view = TestRenderer.Render(new SectionHeader
        {
            Title = title,
            Description = description,
            HeadingLevel = level,
            Size = size,
            Separator = separator,
            Actions = new Slot(() => Span(Attr("data-testid", "kept-action"), Text("Action"))),
        });

        var root = view.Find("[data-slot=section-header]");
        await Assert.That(view.Find("[data-slot=section-header-title]").Tag).IsEqualTo("h2");
        await Assert.That(view.FindAll("[data-slot=section-header-description]").Count).IsEqualTo(0);
        await Assert.That(root.GetAttribute("data-separator")).IsNull();

        title.Value = "Updated";
        description.Value = "Now visible";
        level.Value = 3;
        size.Value = "lg";
        separator.Value = true;

        var updatedTitle = view.Find("[data-slot=section-header-title]");
        var updatedDescription = view.Find("[data-slot=section-header-description]");

        await Assert.That(updatedTitle.Tag).IsEqualTo("h3");
        await Assert.That(updatedTitle.Text).IsEqualTo("Updated");
        await Assert.That(updatedTitle.GetAttribute("class")).Contains("text-2xl");
        await Assert.That(updatedDescription.Text).IsEqualTo("Now visible");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("lg");
        await Assert.That(root.GetAttribute("data-separator")).IsEqualTo("true");
        await Assert.That(view.Find("[data-testid=kept-action]").Text).IsEqualTo("Action");

        description.Value = null;
        separator.Value = false;
        await Assert.That(view.FindAll("[data-slot=section-header-description]").Count).IsEqualTo(0);
        await Assert.That(root.GetAttribute("data-separator")).IsNull();
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        using var view = TestRenderer.Render(new ToggleHost(visible, () => new SectionHeader
        {
            Title = "Cycle header",
            Description = "Cycle description",
            Separator = true,
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=section-header]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=section-header-title]").Text).IsEqualTo("Cycle header");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=section-header]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
