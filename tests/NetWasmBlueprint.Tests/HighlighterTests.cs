using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class HighlighterTests
{
    [Test]
    public async Task LiteralReactiveMatches()
    {
        var query = new Signal<string?>("a.");
        using var view = TestRenderer.Render(new Highlighter { Text = "<A.a.ab>", Query = query, HighlightClass = "custom" });
        await Assert.That(view.FindAll("mark").Count).IsEqualTo(2);
        await Assert.That(view.FindAll("mark")[0].Text).IsEqualTo("A.");
        await Assert.That(view.FindAll("mark")[0].GetAttribute("class")).Contains("custom");
        query.Value = "";
        await Assert.That(view.FindAll("mark").Count).IsEqualTo(0);
        await Assert.That(view.Find("[data-slot=highlighter]").Text).IsEqualTo("<A.a.ab>");
    }

    [Test]
    public async Task CaseSensitiveAndNonOverlapping()
    {
        using var view = TestRenderer.Render(new Highlighter { Text = "AAaaa", Query = "aa", CaseSensitive = true });
        await Assert.That(view.FindAll("mark").Count).IsEqualTo(1);
        await Assert.That(view.Find("mark").Text).IsEqualTo("aa");
    }

    [Test]
    public async Task ForwardsAttributes()
    {
        using var view = TestRenderer.Render(new Highlighter { Attributes = [Class("custom"), Attr("data-testid", "root")] });
        await Assert.That(view.Find("[data-testid=root]").GetAttribute("class")).Contains("custom");
    }
}
