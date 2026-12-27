using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class SpinnerTests
{
    [Test]
    public async Task DefaultSpinnerRendersAccessibleStatusAnimatedSvgAndScreenReaderLabel()
    {
        using var view = TestRenderer.Render(new BpSpinner());

        var root = view.Find("[data-slot=spinner]");
        var svg = view.Find("svg");
        var srOnly = view.Find(".sr-only");

        await Assert.That(root.Tag).IsEqualTo("span");
        await Assert.That(root.GetAttribute("role")).IsEqualTo("status");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("class")).Contains("inline-flex");
        await Assert.That(root.GetAttribute("class")).Contains("size-5");

        await Assert.That(svg.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(svg.GetAttribute("class")).Contains("animate-spin");
        await Assert.That(svg.GetAttribute("class")).Contains("motion-reduce:animate-none");

        await Assert.That(srOnly.Text).IsEqualTo("Loading...");
    }

    [Test]
    public async Task SizePresetsAndUnknownFallbackEmitExpectedClasses()
    {
        var cases = new (string Input, string Normalized, string SizeClass)[]
        {
            ("xs", "xs", "size-3"),
            ("sm", "sm", "size-4"),
            ("default", "default", "size-5"),
            ("lg", "lg", "size-6"),
            ("xl", "xl", "size-8"),
            ("huge", "default", "size-5"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new BpSpinner { Size = item.Input });

            var root = view.Find("[data-slot=spinner]");
            await Assert.That(root.GetAttribute("data-size")).IsEqualTo(item.Normalized);
            await Assert.That(root.GetAttribute("class")).Contains(item.SizeClass);
        }
    }

    [Test]
    public async Task ReactivePropsAndAttributeForwardingUpdateCleanly()
    {
        var size = new Signal<string>("sm");
        var label = new Signal<string>("Saving record...");

        using var view = TestRenderer.Render(new BpSpinner
        {
            Size = size,
            Label = label,
            Attributes = [Attr("data-testid", "save-spinner"), Class("text-primary")],
        });

        var root = view.Find("[data-testid=save-spinner]");
        var srOnly = view.Find(".sr-only");

        await Assert.That(root.GetAttribute("role")).IsEqualTo("status");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("sm");
        await Assert.That(root.GetAttribute("class")).Contains("size-4");
        await Assert.That(root.GetAttribute("class")).Contains("text-primary");
        await Assert.That(srOnly.Text).IsEqualTo("Saving record...");

        size.Value = "xl";
        label.Value = "Finalizing upload...";

        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("xl");
        await Assert.That(root.GetAttribute("class")).Contains("size-8");
        await Assert.That(root.GetAttribute("class")).Contains("text-primary");
        await Assert.That(srOnly.Text).IsEqualTo("Finalizing upload...");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var size = new Signal<string>("default");

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new BpSpinner
        {
            Size = size,
            Label = "Working...",
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=spinner]").Count).IsEqualTo(1);
            await Assert.That(view.Find(".sr-only").Text).IsEqualTo("Working...");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=spinner]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
