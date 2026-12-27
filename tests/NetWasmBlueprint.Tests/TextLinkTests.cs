using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class LinkTests
{
    [Test]
    public async Task ExternalAndDisabled()
    {
        var disabled = new Signal<bool>(false);
        using var view = TestRenderer.Render(new TextLink { External = true, Disabled = disabled, Href = "/docs", Underline = "always" });
        var link = view.Find("a");
        await Assert.That(link.GetAttribute("href")).IsEqualTo("/docs");
        await Assert.That(link.GetAttribute("rel")).IsEqualTo("noopener noreferrer");
        await Assert.That(link.GetAttribute("target")).IsEqualTo("_blank");
        await Assert.That(link.GetAttribute("class")).Contains(" underline");
        disabled.Value = true;
        await Assert.That(link.GetAttribute("aria-disabled")).IsEqualTo("true");
        foreach (var name in new[] { "href", "target", "rel" })
            await Assert.That(link.HasAttribute(name)).IsFalse();
    }

    [Test]
    public async Task Styles()
    {
        foreach (var variant in new[] { "muted", "destructive", "default" })
        {
            using var view = TestRenderer.Render(new TextLink { Variant = variant, Underline = "none" });
            var link = view.Find("a");
            await Assert.That(link.GetAttribute("data-variant")).IsEqualTo(variant);
            await Assert.That(link.GetAttribute("class")).Contains("no-underline");
            await Assert.That(link.HasAttribute("target")).IsFalse();
        }
    }

    [Test]
    public async Task ForwardsAttributes()
    {
        using var view = TestRenderer.Render(new TextLink { Attributes = [Class("custom"), Attr("data-testid", "root")] });
        await Assert.That(view.Find("[data-testid=root]").GetAttribute("class")).Contains("custom");
    }
}
