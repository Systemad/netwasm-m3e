using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class BannerTests
{
    [Test]
    public async Task DismissUpdatesSignalBeforeCallbacks()
    {
        var open = new Signal<bool>(true);
        var calls = new List<string>();
        using var view = TestRenderer.Render(new Banner
        {
            Open = open, Dismissible = true, Variant = "warning", DismissAriaLabel = "Close notice",
            OnOpenChange = value => calls.Add($"{value}/{open.Value}"),
            OnDismiss = () => calls.Add("dismiss")
        });
        await Assert.That(view.Find("[data-slot=banner]").GetAttribute("role")).IsEqualTo("alert");
        var close = view.Find("button");
        await Assert.That(close.GetAttribute("aria-label")).IsEqualTo("Close notice");
        view.Click(close);
        await Assert.That(view.FindAll("button").Count).IsEqualTo(0);
        open.Value = true;
        await Assert.That(view.FindAll("button").Count).IsEqualTo(1);
        await Assert.That(string.Join(",", calls)).IsEqualTo("False/False,dismiss");
    }

    [Test]
    public async Task StartsClosed()
    {
        using var view = TestRenderer.Render(new Banner { DefaultOpen = false });
        await Assert.That(view.FindAll("[data-slot=banner]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task Variants()
    {
        foreach (var variant in new[] { "muted", "info", "destructive", "other" })
        {
            using var view = TestRenderer.Render(new Banner { Variant = variant });
            var banner = view.Find("[data-slot=banner]");
            await Assert.That(banner.GetAttribute("role")).IsEqualTo(variant == "destructive" ? "alert" : "status");
            await Assert.That(view.FindAll("button").Count).IsEqualTo(0);
        }
    }

    [Test]
    public async Task ForwardsAttributes()
    {
        using var view = TestRenderer.Render(new Banner { Attributes = [Class("custom"), Attr("data-testid", "root")] });
        await Assert.That(view.Find("[data-testid=root]").GetAttribute("class")).Contains("custom");
    }
}
