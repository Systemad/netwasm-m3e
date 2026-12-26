using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class SegmentedControlTests
{
    [Test]
    public async Task SelectionAndDisabledGuards()
    {
        var selected = new Signal<string?>("a");
        var disabled = new Signal<bool>(false);
        var changes = new List<string?>();
        using var view = TestRenderer.Render(new SegmentedControl
        {
            Value = selected, Disabled = disabled, FullWidth = true, Size = "lg", OnValueChange = changes.Add,
            ChildContent = new Slot(() => Spread(
                new SegmentedControlItem { Value = "a" },
                new SegmentedControlItem { Value = "b" },
                new SegmentedControlItem { Value = "c", Disabled = true }))
        });
        var items = view.FindAll("input");
        await Assert.That(items[0].GetAttribute("aria-checked")).IsEqualTo("true");
        await Assert.That(items[0].GetAttribute("name")).IsEqualTo(items[1].GetAttribute("name"));
        foreach (var index in new[] { 1, 1, 2 }) view.Dispatch(items[index], new DomEvent("change"));
        await Assert.That(selected.Value).IsEqualTo("b");
        await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("active");
        disabled.Value = true;
        view.Dispatch(items[0], new DomEvent("change"));
        await Assert.That(selected.Value).IsEqualTo("b");
        selected.Value = "a";
        await Assert.That(items[1].GetAttribute("aria-checked")).IsEqualTo("false");
        await Assert.That(changes.Count).IsEqualTo(1);
    }

    [Test]
    public async Task DefaultSelection()
    {
        using var view = TestRenderer.Render(new SegmentedControl
        {
            DefaultValue = "a", ChildContent = new Slot(() => new SegmentedControlItem { Value = "a" })
        });
        await Assert.That(view.Find("input").GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(view.Find("[data-slot=segmented-control]").GetAttribute("role")).IsEqualTo("radiogroup");
    }

    [Test]
    public async Task ForwardsAttributes()
    {
        using var view = TestRenderer.Render(new SegmentedControl { Attributes = [Class("custom"), Attr("data-testid", "root")] });
        await Assert.That(view.Find("[data-testid=root]").GetAttribute("class")).Contains("custom");
    }
}
