using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class KbdTests
{
    [Test]
    public async Task DefaultKbdRendersSemanticKbdAndNormalizesUnknownSize()
    {
        using var view = TestRenderer.Render(new Kbd
        {
            Size = "unknown-size",
            ChildContent = new Slot("Esc"),
        });

        var kbd = view.Find("[data-slot=kbd]");

        await Assert.That(kbd.Tag).IsEqualTo("kbd");
        await Assert.That(kbd.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(kbd.GetAttribute("class")).Contains("bg-muted");
        await Assert.That(kbd.GetAttribute("class")).Contains("text-muted-foreground");
        await Assert.That(kbd.GetAttribute("class")).Contains("h-5");
        await Assert.That(kbd.GetAttribute("class")).Contains("text-xs");
        await Assert.That(kbd.Text).IsEqualTo("Esc");
    }

    [Test]
    public async Task SizePresetsEmitExpectedClasses()
    {
        var cases = new (string Size, string HeightClass, string TextClass)[]
        {
            ("sm", "h-4", "text-[10px]"),
            ("default", "h-5", "text-xs"),
            ("lg", "h-6", "text-sm"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new Kbd
            {
                Size = item.Size,
                ChildContent = new Slot("K"),
            });

            var kbd = view.Find("[data-slot=kbd]");
            await Assert.That(kbd.GetAttribute("data-size")).IsEqualTo(item.Size);
            await Assert.That(kbd.GetAttribute("class")).Contains(item.HeightClass);
            await Assert.That(kbd.GetAttribute("class")).Contains(item.TextClass);
        }
    }

    [Test]
    public async Task KbdGroupComposesNestedKeysAndForwardsAttributes()
    {
        var size = new Signal<string>("sm");

        using var view = TestRenderer.Render(new KbdGroup
        {
            Attributes = [Attr("data-testid", "shortcut-group"), Class("ms-2")],
            ChildContent = new Slot(() => Spread(
                new Kbd { Size = size, Attributes = [Class("uppercase")], ChildContent = new Slot("Ctrl") },
                Span("+"),
                new Kbd { Size = size, ChildContent = new Slot("K") })),
        });

        var group = view.Find("[data-testid=shortcut-group]");
        var keys = view.FindAll("[data-slot=kbd]");

        await Assert.That(group.Tag).IsEqualTo("kbd");
        await Assert.That(group.GetAttribute("data-slot")).IsEqualTo("kbd-group");
        await Assert.That(group.GetAttribute("class")).Contains("inline-flex");
        await Assert.That(group.GetAttribute("class")).Contains("items-center");
        await Assert.That(group.GetAttribute("class")).Contains("gap-1");
        await Assert.That(group.GetAttribute("class")).Contains("ms-2");

        await Assert.That(keys.Count).IsEqualTo(2);
        await Assert.That(keys[0].Text).IsEqualTo("Ctrl");
        await Assert.That(keys[0].GetAttribute("data-size")).IsEqualTo("sm");
        await Assert.That(keys[0].GetAttribute("class")).Contains("uppercase");
        await Assert.That(keys[1].Text).IsEqualTo("K");

        size.Value = "lg";
        await Assert.That(keys[0].GetAttribute("data-size")).IsEqualTo("lg");
        await Assert.That(keys[0].GetAttribute("class")).Contains("h-6");
        await Assert.That(keys[0].GetAttribute("class")).Contains("uppercase");
        await Assert.That(keys[1].GetAttribute("data-size")).IsEqualTo("lg");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new KbdGroup
        {
            ChildContent = new Slot(() => Spread(
                new Kbd { ChildContent = new Slot("Ctrl") },
                new Kbd { ChildContent = new Slot("S") })),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=kbd-group]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=kbd]").Count).IsEqualTo(2);

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=kbd-group]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=kbd]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
