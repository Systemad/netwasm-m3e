using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class ButtonGroupTests
{
    [Test]
    public async Task DefaultHorizontalButtonGroupRendersGroupRoleDataAttributesAndLogicalClasses()
    {
        using var view = TestRenderer.Render(new ButtonGroup
        {
            Orientation = "unknown",
            Attributes = [Attr("aria-label", "Formatting"), Attr("data-testid", "fmt-group"), Class("shadow-xs")],
            ChildContent = new Slot(() => Spread(
                Button(Attr("type", "button"), Text("Bold")),
                Button(Attr("type", "button"), Text("Italic")),
                Button(Attr("type", "button"), Text("Underline")))),
        });

        var group = view.Find("[data-testid=fmt-group]");
        var classes = group.GetAttribute("class") ?? "";

        await Assert.That(group.Tag).IsEqualTo("div");
        await Assert.That(group.GetAttribute("role")).IsEqualTo("group");
        await Assert.That(group.GetAttribute("data-slot")).IsEqualTo("button-group");
        await Assert.That(group.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(group.GetAttribute("aria-label")).IsEqualTo("Formatting");
        await Assert.That(classes).Contains("flex-row");
        await Assert.That(classes).Contains("rounded-s-none");
        await Assert.That(classes).Contains("rounded-e-none");
        await Assert.That(classes).Contains("border-s-0");
        await Assert.That(classes).Contains("shadow-xs");
        await Assert.That(classes).DoesNotContain("rounded-l");
        await Assert.That(classes).DoesNotContain("rounded-r");
        await Assert.That(classes).DoesNotContain("border-l");
        await Assert.That(classes).DoesNotContain("border-r");
        await Assert.That(view.FindAll("button").Count).IsEqualTo(3);
    }

    [Test]
    public async Task VerticalButtonGroupEmitsVerticalClassesAndOrientation()
    {
        using var view = TestRenderer.Render(new ButtonGroup
        {
            Orientation = "vertical",
            ChildContent = new Slot(() => Spread(
                Button(Attr("type", "button"), Text("Top")),
                Button(Attr("type", "button"), Text("Bottom")))),
        });

        var group = view.Find("[data-slot=button-group]");
        var classes = group.GetAttribute("class") ?? "";

        await Assert.That(group.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(classes).Contains("flex-col");
        await Assert.That(classes).Contains("rounded-t-none");
        await Assert.That(classes).Contains("rounded-b-none");
        await Assert.That(classes).Contains("border-t-0");
    }

    [Test]
    public async Task SeparatorAndTextSubcomponentsRenderSemanticsOrientationsAndAttributes()
    {
        using (var view = TestRenderer.Render(new ButtonGroup
        {
            ChildContent = new Slot(() => Spread(
                new ButtonGroupText
                {
                    Attributes = [Attr("data-testid", "group-label"), Class("font-mono")],
                    ChildContent = new Slot("Actions"),
                },
                Button(Attr("type", "button"), Text("Edit")),
                new ButtonGroupSeparator
                {
                    Attributes = [Attr("data-testid", "group-sep"), Class("bg-input")],
                },
                Button(Attr("type", "button"), Text("Delete")))),
        }))
        {
            var text = view.Find("[data-testid=group-label]");
            var separator = view.Find("[data-testid=group-sep]");

            await Assert.That(text.Tag).IsEqualTo("div");
            await Assert.That(text.GetAttribute("data-slot")).IsEqualTo("button-group-text");
            await Assert.That(text.Text).IsEqualTo("Actions");
            await Assert.That(text.GetAttribute("class")).Contains("bg-muted");
            await Assert.That(text.GetAttribute("class")).Contains("font-mono");

            await Assert.That(separator.Tag).IsEqualTo("div");
            await Assert.That(separator.GetAttribute("role")).IsEqualTo("separator");
            await Assert.That(separator.GetAttribute("data-slot")).IsEqualTo("button-group-separator");
            await Assert.That(separator.GetAttribute("data-orientation")).IsEqualTo("vertical");
            await Assert.That(separator.GetAttribute("aria-orientation")).IsEqualTo("vertical");
            await Assert.That(separator.GetAttribute("class")).Contains("w-px");
            await Assert.That(separator.GetAttribute("class")).Contains("bg-input");
        }

        using (var horizontalView = TestRenderer.Render(new ButtonGroupSeparator
        {
            Orientation = "horizontal",
        }))
        {
            var separator = horizontalView.Find("[data-slot=button-group-separator]");
            await Assert.That(separator.GetAttribute("data-orientation")).IsEqualTo("horizontal");
            await Assert.That(separator.GetAttribute("aria-orientation")).IsEqualTo("horizontal");
            await Assert.That(separator.GetAttribute("class")).Contains("h-px");
            await Assert.That(separator.GetAttribute("class")).Contains("w-full");
        }
    }

    [Test]
    public async Task ReactiveOrientationUpdatesButtonGroupAndSeparator()
    {
        var groupOrientation = new Signal<string>("horizontal");
        var sepOrientation = new Signal<string>("vertical");

        using var view = TestRenderer.Render(new ButtonGroup
        {
            Orientation = groupOrientation,
            ChildContent = new Slot(() => Spread(
                Button(Attr("type", "button"), Text("One")),
                new ButtonGroupSeparator { Orientation = sepOrientation },
                Button(Attr("type", "button"), Text("Two")))),
        });

        var group = view.Find("[data-slot=button-group]");
        var separator = view.Find("[data-slot=button-group-separator]");

        await Assert.That(group.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(group.GetAttribute("class")).Contains("rounded-s-none");
        await Assert.That(separator.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(separator.GetAttribute("class")).Contains("w-px");

        groupOrientation.Value = "vertical";
        sepOrientation.Value = "horizontal";

        await Assert.That(group.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(group.GetAttribute("class")).Contains("rounded-t-none");
        await Assert.That(separator.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(separator.GetAttribute("aria-orientation")).IsEqualTo("horizontal");
        await Assert.That(separator.GetAttribute("class")).Contains("h-px");

        groupOrientation.Value = "horizontal";
        sepOrientation.Value = "vertical";

        await Assert.That(group.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(separator.GetAttribute("data-orientation")).IsEqualTo("vertical");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        using var view = TestRenderer.Render(new ToggleHost(visible, () => new ButtonGroup
        {
            ChildContent = new Slot(() => Spread(
                new ButtonGroupText { ChildContent = new Slot("Label") },
                Button(Attr("type", "button"), Text("A")),
                new ButtonGroupSeparator(),
                Button(Attr("type", "button"), Text("B")))),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=button-group]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=button-group-separator]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=button-group-text]").Text).IsEqualTo("Label");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=button-group]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
