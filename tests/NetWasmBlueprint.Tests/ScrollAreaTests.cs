using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class ScrollAreaTests
{
    [Test]
    public async Task DefaultScrollAreaRendersVerticalAutoViewportAndNormalizesUnknownInputs()
    {
        using var view = TestRenderer.Render(new ScrollArea
        {
            Orientation = "diagonal",
            Scrollbar = "unknown",
            ChildContent = new Slot(() => Div(Attr("data-testid", "scroll-content"), Text("Scrollable body"))),
        });

        var root = view.Find("[data-slot=scroll-area]");
        var viewport = view.Find("[data-slot=scroll-area-viewport]");
        var content = view.Find("[data-testid=scroll-content]");

        await Assert.That(root.Tag).IsEqualTo("div");
        await Assert.That(root.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(root.GetAttribute("data-scrollbar")).IsEqualTo("auto");
        await Assert.That(root.GetAttribute("style")).IsNull();
        await Assert.That(root.GetAttribute("class")).Contains("overflow-hidden");

        await Assert.That(viewport.Tag).IsEqualTo("div");
        await Assert.That(viewport.GetAttribute("tabindex")).IsEqualTo("0");
        await Assert.That(viewport.GetAttribute("class")).Contains("overflow-y-auto");
        await Assert.That(viewport.GetAttribute("class")).Contains("overflow-x-hidden");
        await Assert.That(viewport.GetAttribute("class")).Contains("[scrollbar-width:thin]");
        await Assert.That(content.Text).IsEqualTo("Scrollable body");
    }

    [Test]
    public async Task OrientationAndScrollbarVariantsEmitExpectedOverflowAndScrollbarClasses()
    {
        var cases = new (string Orientation, string Scrollbar, string ExpectedOverflow, string ExpectedScrollbar)[]
        {
            ("vertical", "auto", "overflow-y-auto overflow-x-hidden", "[scrollbar-width:thin]"),
            ("horizontal", "auto", "overflow-x-auto overflow-y-hidden", "[scrollbar-width:thin]"),
            ("both", "auto", "overflow-auto", "[scrollbar-width:thin]"),
            ("vertical", "hidden", "overflow-y-auto overflow-x-hidden", "[scrollbar-width:none]"),
            ("horizontal", "hidden", "overflow-x-auto overflow-y-hidden", "[&::-webkit-scrollbar]:hidden"),
            ("both", "hidden", "overflow-auto", "[scrollbar-width:none]"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new ScrollArea
            {
                Orientation = item.Orientation,
                Scrollbar = item.Scrollbar,
                ChildContent = new Slot("Items"),
            });

            var root = view.Find("[data-slot=scroll-area]");
            var viewport = view.Find("[data-slot=scroll-area-viewport]");

            await Assert.That(root.GetAttribute("data-orientation")).IsEqualTo(item.Orientation);
            await Assert.That(root.GetAttribute("data-scrollbar")).IsEqualTo(item.Scrollbar);
            await Assert.That(viewport.GetAttribute("class")).Contains(item.ExpectedOverflow);
            await Assert.That(viewport.GetAttribute("class")).Contains(item.ExpectedScrollbar);
        }
    }

    [Test]
    public async Task HeightViewportClassAndCallerAttributesForwardCorrectly()
    {
        using var view = TestRenderer.Render(new ScrollArea
        {
            Height = "  16rem  ",
            ViewportClass = "p-4 gap-2",
            Attributes = [Class("rounded-md border"), Attr("data-testid", "custom-scroll"), Attr("aria-label", "Logs")],
            ChildContent = new Slot("Log lines"),
        });

        var root = view.Find("[data-testid=custom-scroll]");
        var viewport = view.Find("[data-slot=scroll-area-viewport]");

        await Assert.That(root.GetAttribute("aria-label")).IsEqualTo("Logs");
        await Assert.That(root.GetAttribute("style")).IsEqualTo("height: 16rem");
        await Assert.That(root.GetAttribute("class")).Contains("rounded-md border");
        await Assert.That(root.GetAttribute("class")).Contains("relative");
        await Assert.That(viewport.GetAttribute("class")).Contains("p-4 gap-2");
        await Assert.That(viewport.Text).IsEqualTo("Log lines");
    }

    [Test]
    public async Task ReactivePropsUpdateOrientationScrollbarHeightAndViewportClass()
    {
        var orientation = new Signal<string>("vertical");
        var scrollbar = new Signal<string>("auto");
        var height = new Signal<string?>(null);
        var viewportClass = new Signal<string?>(null);

        using var view = TestRenderer.Render(new ScrollArea
        {
            Orientation = orientation,
            Scrollbar = scrollbar,
            Height = height,
            ViewportClass = viewportClass,
            ChildContent = new Slot("Dynamic content"),
        });

        var root = view.Find("[data-slot=scroll-area]");
        var viewport = view.Find("[data-slot=scroll-area-viewport]");

        await Assert.That(root.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(root.GetAttribute("data-scrollbar")).IsEqualTo("auto");
        await Assert.That(root.GetAttribute("style")).IsNull();

        orientation.Value = "horizontal";
        scrollbar.Value = "hidden";
        height.Value = "20rem";
        viewportClass.Value = "p-6";

        await Assert.That(root.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(root.GetAttribute("data-scrollbar")).IsEqualTo("hidden");
        await Assert.That(root.GetAttribute("style")).IsEqualTo("height: 20rem");
        await Assert.That(viewport.GetAttribute("class")).Contains("overflow-x-auto");
        await Assert.That(viewport.GetAttribute("class")).Contains("[scrollbar-width:none]");
        await Assert.That(viewport.GetAttribute("class")).Contains("p-6");

        orientation.Value = "both";
        height.Value = "   ";
        viewportClass.Value = null;

        await Assert.That(root.GetAttribute("data-orientation")).IsEqualTo("both");
        await Assert.That(root.GetAttribute("style")).IsNull();
        await Assert.That(viewport.GetAttribute("class")).Contains("overflow-auto");
        await Assert.That(viewport.GetAttribute("class")).DoesNotContain("p-6");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        using var view = TestRenderer.Render(new ToggleHost(visible, () => new ScrollArea
        {
            Height = "12rem",
            Orientation = "both",
            ChildContent = new Slot("Cycle content"),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=scroll-area]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=scroll-area-viewport]").Text).IsEqualTo("Cycle content");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=scroll-area]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
