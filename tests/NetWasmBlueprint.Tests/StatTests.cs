using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class StatTests
{
    [Test]
    public async Task SizesAndVariants()
    {
        foreach (var size in new[] { "sm", "lg", "default" })
        foreach (var variant in new[] { "plain", "card" })
        {
            using var view = TestRenderer.Render(new Stat { Size = size, Variant = variant });
            var root = view.Find("[data-slot=stat]");
            await Assert.That(root.GetAttribute("data-size")).IsEqualTo(size);
            await Assert.That(root.GetAttribute("data-variant")).IsEqualTo(variant);
        }
    }

    [Test]
    public async Task Parts()
    {
        foreach (var trend in new[] { "up", "down", "neutral" })
        {
            using var view = TestRenderer.Render(new Stat
            {
                ChildContent = new Slot(() => Spread(new StatIcon(), new StatLabel(), new StatValue(), new StatDelta { Trend = trend }, new StatDescription()))
            });
            await Assert.That(view.Find("[data-slot=stat-value]").GetAttribute("class")).Contains("tabular-nums");
            await Assert.That(view.Find("[data-slot=stat-delta]").GetAttribute("data-trend")).IsEqualTo(trend);
        }
    }

    [Test]
    public async Task ForwardsAttributes()
    {
        using var view = TestRenderer.Render(new Stat { Attributes = [Class("custom"), Attr("data-testid", "root")] });
        await Assert.That(view.Find("[data-testid=root]").GetAttribute("class")).Contains("custom");
    }
}
