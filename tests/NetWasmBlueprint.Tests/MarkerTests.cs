using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class MarkerTests
{
    [Test]
    public async Task SizesAndVariants()
    {
        foreach (var size in new[] { "sm", "lg", "default" })
        foreach (var variant in new[] { "default", "outline", "muted", "secondary", "destructive" })
        {
            using var view = TestRenderer.Render(new Marker { Size = size, Variant = variant });
            var root = view.Find("[data-slot=marker]");
            await Assert.That(root.GetAttribute("data-size")).IsEqualTo(size);
            await Assert.That(root.GetAttribute("data-variant")).IsEqualTo(variant);
        }
    }

    [Test]
    public async Task Parts()
    {
        using var view = TestRenderer.Render(new Marker
        {
            ChildContent = new Slot(() => Spread(new MarkerIcon(), new MarkerContent { ChildContent = new Slot("Ready") }))
        });
        await Assert.That(view.Find("[data-slot=marker-icon]").GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(view.Find("[data-slot=marker-content]").Text).IsEqualTo("Ready");
    }

    [Test]
    public async Task ForwardsAttributes()
    {
        using var view = TestRenderer.Render(new Marker { Attributes = [Class("custom"), Attr("data-testid", "root")] });
        await Assert.That(view.Find("[data-testid=root]").GetAttribute("class")).Contains("custom");
    }
}
