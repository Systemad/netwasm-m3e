using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class EmptyTests
{
    [Test]
    public async Task DefaultEmptyRendersCleanlyAndNormalizesUnknownSizes()
    {
        using var view = TestRenderer.Render(new Empty
        {
            Title = "No items yet",
            Description = "Add your first item to get started.",
            Size = "unknown-size",
        });

        var root = view.Find("[data-slot=empty]");
        var title = view.Find("[data-slot=empty-title]");
        var description = view.Find("[data-slot=empty-description]");

        await Assert.That(root.Tag).IsEqualTo("div");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("class")).Contains("py-12");
        await Assert.That(root.GetAttribute("class")).Contains("text-center");

        await Assert.That(title.Tag).IsEqualTo("h3");
        await Assert.That(title.Text).IsEqualTo("No items yet");
        await Assert.That(title.GetAttribute("class")).Contains("text-lg");

        await Assert.That(description.Tag).IsEqualTo("p");
        await Assert.That(description.Text).IsEqualTo("Add your first item to get started.");
        await Assert.That(description.GetAttribute("class")).Contains("text-muted-foreground");

        await Assert.That(view.FindAll("[data-slot=empty-icon]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=empty-content]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=empty-action]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task SizeVariantsEmitExpectedClassesAcrossRootIconAndTitle()
    {
        var cases = new (string Input, string Normalized, string PaddingClass, string IconClass, string TitleClass)[]
        {
            ("sm", "sm", "py-6", "size-8", "text-sm"),
            ("default", "default", "py-12", "size-12", "text-lg"),
            ("lg", "lg", "py-20", "size-16", "text-xl"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new Empty
            {
                Size = item.Input,
                Title = "Empty title",
                Icon = new Slot(() => Span("icon")),
            });

            var root = view.Find("[data-slot=empty]");
            var icon = view.Find("[data-slot=empty-icon]");
            var title = view.Find("[data-slot=empty-title]");

            await Assert.That(root.GetAttribute("data-size")).IsEqualTo(item.Normalized);
            await Assert.That(root.GetAttribute("class")).Contains(item.PaddingClass);
            await Assert.That(icon.GetAttribute("class")).Contains(item.IconClass);
            await Assert.That(title.GetAttribute("class")).Contains(item.TitleClass);
        }
    }

    [Test]
    public async Task SlotsRenderIconChildContentAndActionSeparately()
    {
        using var view = TestRenderer.Render(new Empty
        {
            Title = "   ",
            Description = "",
            Icon = new Slot(() => Span(Attr("data-testid", "icon-node"), "I")),
            ChildContent = new Slot(() => P(Attr("data-testid", "content-node"), "Extra details")),
            Action = new Slot(() => Button(Attr("data-testid", "action-node"), "Create")),
        });

        await Assert.That(view.FindAll("[data-slot=empty-title]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=empty-description]").Count).IsEqualTo(0);
        await Assert.That(view.Find("[data-slot=empty-icon]").Text).IsEqualTo("I");
        await Assert.That(view.Find("[data-slot=empty-content]").Text).IsEqualTo("Extra details");
        await Assert.That(view.Find("[data-slot=empty-action]").Text).IsEqualTo("Create");
        await Assert.That(view.Find("[data-testid=action-node]").Tag).IsEqualTo("button");
    }

    [Test]
    public async Task CallerAttributesAndClassesForwardToRoot()
    {
        using var view = TestRenderer.Render(new Empty
        {
            Title = "Nothing found",
            Attributes =
            [
                Attr("data-testid", "empty-box"),
                Attr("role", "status"),
                Attr("aria-live", "polite"),
                Class("rounded-lg border border-dashed"),
            ],
        });

        var root = view.Find("[data-testid=empty-box]");
        await Assert.That(root.GetAttribute("data-slot")).IsEqualTo("empty");
        await Assert.That(root.GetAttribute("role")).IsEqualTo("status");
        await Assert.That(root.GetAttribute("aria-live")).IsEqualTo("polite");
        await Assert.That(root.GetAttribute("class")).Contains("rounded-lg border border-dashed");
        await Assert.That(root.GetAttribute("class")).Contains("flex-col");
    }

    [Test]
    public async Task ReactivePropsUpdateTitleDescriptionAndSizeWithoutRemount()
    {
        var title = new Signal<string?>("Initial title");
        var description = new Signal<string?>("Initial description");
        var size = new Signal<string>("sm");

        using var view = TestRenderer.Render(new Empty
        {
            Title = title,
            Description = description,
            Size = size,
        });

        var root = view.Find("[data-slot=empty]");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("sm");
        await Assert.That(view.Find("[data-slot=empty-title]").Text).IsEqualTo("Initial title");
        await Assert.That(view.Find("[data-slot=empty-description]").Text).IsEqualTo("Initial description");

        title.Value = "Updated title";
        description.Value = null;
        size.Value = "lg";

        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("lg");
        await Assert.That(root.GetAttribute("class")).Contains("py-20");
        await Assert.That(view.Find("[data-slot=empty-title]").Text).IsEqualTo("Updated title");
        await Assert.That(view.Find("[data-slot=empty-title]").GetAttribute("class")).Contains("text-xl");
        await Assert.That(view.FindAll("[data-slot=empty-description]").Count).IsEqualTo(0);

        title.Value = "   ";
        description.Value = "Restored description";
        await Assert.That(view.FindAll("[data-slot=empty-title]").Count).IsEqualTo(0);
        await Assert.That(view.Find("[data-slot=empty-description]").Text).IsEqualTo("Restored description");
    }

    [Test]
    public async Task SupportsTwentyMountUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var title = new Signal<string?>("Cycle 0");

        using var view = TestRenderer.Render(new Host(() => Div(When(
            () => visible.Value,
            () => new Empty
            {
                Title = title,
                Description = "Lifecycle check",
                Icon = new Slot(() => Span("Icon")),
                Action = new Slot(() => Button("Retry")),
            }.Render()))));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=empty]").Count).IsEqualTo(0);

            title.Value = $"Cycle {i}";
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=empty]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=empty-title]").Text).IsEqualTo($"Cycle {i}");
        }
    }

    private sealed class Host(Func<Node> build) : Component
    {
        protected override Node Build() => build();
    }
}
