using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class ToggleTests
{
    [Test]
    public async Task DefaultToggleRendersNativeButtonAndNormalizesUnknownProps()
    {
        using var view = TestRenderer.Render(new BpToggle
        {
            Variant = "unknown-variant",
            Size = "giant",
            ChildContent = new Slot("Bold"),
        });

        var button = view.Find("[data-slot=toggle]");

        await Assert.That(button.Tag).IsEqualTo("button");
        await Assert.That(button.GetAttribute("type")).IsEqualTo("button");
        await Assert.That(button.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(button.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(button.GetAttribute("data-state")).IsEqualTo("off");
        await Assert.That(button.GetAttribute("aria-pressed")).IsEqualTo("false");
        await Assert.That(button.HasAttribute("disabled")).IsFalse();
        await Assert.That(button.GetAttribute("data-disabled")).IsNull();
        await Assert.That(button.GetAttribute("class")).Contains("h-9");
        await Assert.That(button.GetAttribute("class")).Contains("bg-transparent");
        await Assert.That(button.Text).IsEqualTo("Bold");
    }

    [Test]
    public async Task ToggleVariantAndSizeCombinationsEmitExpectedClasses()
    {
        var cases = new (string Variant, string Size, string VariantClass, string SizeClass)[]
        {
            ("default", "sm", "bg-transparent", "h-8"),
            ("default", "default", "bg-transparent", "h-9"),
            ("default", "lg", "bg-transparent", "h-10"),
            ("outline", "sm", "border-input", "h-8"),
            ("outline", "default", "border-input", "h-9"),
            ("outline", "lg", "border-input", "h-10"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new BpToggle
            {
                Variant = item.Variant,
                Size = item.Size,
                ChildContent = new Slot("Action"),
            });

            var button = view.Find("[data-slot=toggle]");
            await Assert.That(button.GetAttribute("data-variant")).IsEqualTo(item.Variant);
            await Assert.That(button.GetAttribute("data-size")).IsEqualTo(item.Size);
            await Assert.That(button.GetAttribute("class")).Contains(item.VariantClass);
            await Assert.That(button.GetAttribute("class")).Contains(item.SizeClass);
        }
    }

    [Test]
    public async Task UncontrolledToggleRespectsDefaultPressedAndInvokesOnPressedChange()
    {
        var changes = new List<bool>();

        using var view = TestRenderer.Render(new BpToggle
        {
            DefaultPressed = true,
            OnPressedChange = v => changes.Add(v),
            ChildContent = new Slot("Bookmark"),
        });

        var button = view.Find("[data-slot=toggle]");
        await Assert.That(button.GetAttribute("data-state")).IsEqualTo("on");
        await Assert.That(button.GetAttribute("aria-pressed")).IsEqualTo("true");

        view.Click(button);
        await Assert.That(button.GetAttribute("data-state")).IsEqualTo("off");
        await Assert.That(button.GetAttribute("aria-pressed")).IsEqualTo("false");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsFalse();

        view.Click(button);
        await Assert.That(button.GetAttribute("data-state")).IsEqualTo("on");
        await Assert.That(button.GetAttribute("aria-pressed")).IsEqualTo("true");
        await Assert.That(changes.Count).IsEqualTo(2);
        await Assert.That(changes[1]).IsTrue();
    }

    [Test]
    public async Task ControlledToggleSyncsTwoWayWithClicksAndExternalUpdates()
    {
        var pressed = new Signal<bool>(false);
        var changes = new List<bool>();

        using var view = TestRenderer.Render(new BpToggle
        {
            Pressed = pressed,
            OnPressedChange = v => changes.Add(v),
            Attributes = [Attr("aria-label", "BpToggle italic"), Class("tracking-wide")],
            ChildContent = new Slot("I"),
        });

        var button = view.Find("[data-slot=toggle]");
        await Assert.That(button.GetAttribute("aria-label")).IsEqualTo("BpToggle italic");
        await Assert.That(button.GetAttribute("class")).Contains("tracking-wide");
        await Assert.That(button.GetAttribute("data-state")).IsEqualTo("off");

        view.Click(button);
        await Assert.That(pressed.Value).IsTrue();
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsTrue();
        await Assert.That(button.GetAttribute("data-state")).IsEqualTo("on");
        await Assert.That(button.GetAttribute("aria-pressed")).IsEqualTo("true");

        // External signal update changes state without firing OnPressedChange.
        pressed.Value = false;
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(button.GetAttribute("data-state")).IsEqualTo("off");
        await Assert.That(button.GetAttribute("aria-pressed")).IsEqualTo("false");
    }

    [Test]
    public async Task DisabledToggleBlocksClickAndCallback()
    {
        var pressed = new Signal<bool>(false);
        var callbackCount = 0;

        using var view = TestRenderer.Render(new BpToggle
        {
            Pressed = pressed,
            Disabled = true,
            OnPressedChange = _ => callbackCount++,
            ChildContent = new Slot("Locked"),
        });

        var button = view.Find("[data-slot=toggle]");
        await Assert.That(button.HasAttribute("disabled")).IsTrue();
        await Assert.That(button.GetAttribute("data-disabled")).IsEqualTo("true");

        view.Click(button);
        await Assert.That(pressed.Value).IsFalse();
        await Assert.That(callbackCount).IsEqualTo(0);
        await Assert.That(button.GetAttribute("data-state")).IsEqualTo("off");
    }

    [Test]
    public async Task ToggleGroupSingleModeSupportsUncontrolledAndControlledSelection()
    {
        var changes = new List<string?>();

        using (var uncontrolled = TestRenderer.Render(new BpToggleGroup
        {
            Type = "single",
            DefaultValue = "start",
            OnValueChange = v => changes.Add(v),
            ChildContent = new Slot(() => Spread(
                new BpToggleGroupItem { Value = "start", ChildContent = new Slot("Start") },
                new BpToggleGroupItem { Value = "center", ChildContent = new Slot("Center") },
                new BpToggleGroupItem { Value = "end", ChildContent = new Slot("End") })),
        }))
        {
            var group = uncontrolled.Find("[data-slot=toggle-group]");
            var items = uncontrolled.FindAll("[data-slot=toggle-group-item]");

            await Assert.That(group.Tag).IsEqualTo("div");
            await Assert.That(group.GetAttribute("role")).IsEqualTo("group");
            await Assert.That(group.GetAttribute("data-type")).IsEqualTo("single");
            await Assert.That(items.Count).IsEqualTo(3);

            await Assert.That(items[0].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(items[0].GetAttribute("aria-pressed")).IsEqualTo("true");
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("off");
            await Assert.That(items[1].GetAttribute("aria-pressed")).IsEqualTo("false");

            // Selecting another item switches selection.
            uncontrolled.Click(items[1]);
            await Assert.That(items[0].GetAttribute("data-state")).IsEqualTo("off");
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(changes.Count).IsEqualTo(1);
            await Assert.That(changes[0]).IsEqualTo("center");

            // Clicking the active item deselects it to null.
            uncontrolled.Click(items[1]);
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("off");
            await Assert.That(items[1].GetAttribute("aria-pressed")).IsEqualTo("false");
            await Assert.That(changes.Count).IsEqualTo(2);
            await Assert.That(changes[1]).IsNull();
        }

        var selected = new Signal<string?>("center");
        var controlledChanges = new List<string?>();

        using (var controlled = TestRenderer.Render(new BpToggleGroup
        {
            Type = "single",
            Value = selected,
            OnValueChange = v => controlledChanges.Add(v),
            ChildContent = new Slot(() => Spread(
                new BpToggleGroupItem { Value = "start", ChildContent = new Slot("Start") },
                new BpToggleGroupItem { Value = "center", ChildContent = new Slot("Center") },
                new BpToggleGroupItem { Value = "end", ChildContent = new Slot("End") })),
        }))
        {
            var items = controlled.FindAll("[data-slot=toggle-group-item]");
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("on");

            controlled.Click(items[2]);
            await Assert.That(selected.Value).IsEqualTo("end");
            await Assert.That(controlledChanges.Count).IsEqualTo(1);
            await Assert.That(controlledChanges[0]).IsEqualTo("end");
            await Assert.That(items[2].GetAttribute("data-state")).IsEqualTo("on");

            selected.Value = "start";
            await Assert.That(controlledChanges.Count).IsEqualTo(1);
            await Assert.That(items[0].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(items[2].GetAttribute("data-state")).IsEqualTo("off");
        }
    }

    [Test]
    public async Task ToggleGroupMultipleModeSupportsUncontrolledAndControlledSelection()
    {
        var changes = new List<IReadOnlyList<string>>();

        using (var uncontrolled = TestRenderer.Render(new BpToggleGroup
        {
            Type = "multiple",
            DefaultValues = ["bold"],
            OnValuesChange = v => changes.Add(v),
            ChildContent = new Slot(() => Spread(
                new BpToggleGroupItem { Value = "bold", ChildContent = new Slot("B") },
                new BpToggleGroupItem { Value = "italic", ChildContent = new Slot("I") },
                new BpToggleGroupItem { Value = "underline", ChildContent = new Slot("U") })),
        }))
        {
            var group = uncontrolled.Find("[data-slot=toggle-group]");
            var items = uncontrolled.FindAll("[data-slot=toggle-group-item]");

            await Assert.That(group.GetAttribute("data-type")).IsEqualTo("multiple");
            await Assert.That(items[0].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("off");

            uncontrolled.Click(items[1]);
            await Assert.That(items[0].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(changes.Count).IsEqualTo(1);
            await Assert.That(changes[0].Count).IsEqualTo(2);

            uncontrolled.Click(items[0]);
            await Assert.That(items[0].GetAttribute("data-state")).IsEqualTo("off");
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(changes.Count).IsEqualTo(2);
            await Assert.That(changes[1].Count).IsEqualTo(1);
            await Assert.That(changes[1][0]).IsEqualTo("italic");
        }

        var selected = new Signal<IReadOnlyList<string>>(["italic"]);
        var controlledChanges = new List<IReadOnlyList<string>>();

        using (var controlled = TestRenderer.Render(new BpToggleGroup
        {
            Type = "multiple",
            Values = selected,
            OnValuesChange = v => controlledChanges.Add(v),
            ChildContent = new Slot(() => Spread(
                new BpToggleGroupItem { Value = "bold", ChildContent = new Slot("B") },
                new BpToggleGroupItem { Value = "italic", ChildContent = new Slot("I") },
                new BpToggleGroupItem { Value = "underline", ChildContent = new Slot("U") })),
        }))
        {
            var items = controlled.FindAll("[data-slot=toggle-group-item]");
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("on");

            controlled.Click(items[2]);
            await Assert.That(selected.Value.Count).IsEqualTo(2);
            await Assert.That(controlledChanges.Count).IsEqualTo(1);
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(items[2].GetAttribute("data-state")).IsEqualTo("on");

            selected.Value = ["bold"];
            await Assert.That(controlledChanges.Count).IsEqualTo(1);
            await Assert.That(items[0].GetAttribute("data-state")).IsEqualTo("on");
            await Assert.That(items[1].GetAttribute("data-state")).IsEqualTo("off");
            await Assert.That(items[2].GetAttribute("data-state")).IsEqualTo("off");
        }
    }

    [Test]
    public async Task ToggleGroupContextPropagatesVariantSizeOrientationDisabledAndLogicalSegmentedClasses()
    {
        var variant = new Signal<string>("outline");
        var size = new Signal<string>("sm");
        var orientation = new Signal<string>("horizontal");
        var groupDisabled = new Signal<bool>(false);
        var selected = new Signal<string?>("a");
        var callbackCount = 0;

        using (var view = TestRenderer.Render(new BpToggleGroup
        {
            Type = "single",
            Variant = variant,
            Size = size,
            Orientation = orientation,
            Disabled = groupDisabled,
            Value = selected,
            OnValueChange = _ => callbackCount++,
            Attributes = [Attr("aria-label", "Segmented"), Class("my-group")],
            ChildContent = new Slot(() => Spread(
                new BpToggleGroupItem { Value = "a", Attributes = [Class("item-a")], ChildContent = new Slot("A") },
                new BpToggleGroupItem { Value = "b", Disabled = true, ChildContent = new Slot("B") },
                new BpToggleGroupItem { Value = "c", ChildContent = new Slot("C") })),
        }))
        {
            var group = view.Find("[data-slot=toggle-group]");
            var items = view.FindAll("[data-slot=toggle-group-item]");

            await Assert.That(group.GetAttribute("aria-label")).IsEqualTo("Segmented");
            await Assert.That(group.GetAttribute("class")).Contains("my-group");
            await Assert.That(group.GetAttribute("data-variant")).IsEqualTo("outline");
            await Assert.That(group.GetAttribute("data-size")).IsEqualTo("sm");
            await Assert.That(group.GetAttribute("data-orientation")).IsEqualTo("horizontal");

            await Assert.That(items[0].GetAttribute("class")).Contains("first:rounded-s-md");
            await Assert.That(items[0].GetAttribute("class")).Contains("last:rounded-e-md");
            await Assert.That(items[0].GetAttribute("class")).Contains("border-s-0");
            await Assert.That(items[0].GetAttribute("class")).Contains("first:border-s");
            await Assert.That(items[0].GetAttribute("class")).Contains("h-8");
            await Assert.That(items[0].GetAttribute("class")).Contains("item-a");

            // Individually disabled item blocks clicks.
            await Assert.That(items[1].HasAttribute("disabled")).IsTrue();
            view.Click(items[1]);
            await Assert.That(selected.Value).IsEqualTo("a");
            await Assert.That(callbackCount).IsEqualTo(0);

            // Reactive orientation, size, and disabled updates propagate without remounting.
            orientation.Value = "vertical";
            size.Value = "lg";
            groupDisabled.Value = true;

            await Assert.That(group.GetAttribute("data-orientation")).IsEqualTo("vertical");
            await Assert.That(group.GetAttribute("aria-disabled")).IsEqualTo("true");
            await Assert.That(group.GetAttribute("data-disabled")).IsEqualTo("true");
            await Assert.That(items[0].GetAttribute("class")).Contains("first:rounded-t-md");
            await Assert.That(items[0].GetAttribute("class")).Contains("last:rounded-b-md");
            await Assert.That(items[0].GetAttribute("class")).Contains("h-10");
            await Assert.That(items[0].GetAttribute("class")).Contains("item-a");
            await Assert.That(items[2].HasAttribute("disabled")).IsTrue();

            view.Click(items[2]);
            await Assert.That(selected.Value).IsEqualTo("a");
            await Assert.That(callbackCount).IsEqualTo(0);
        }

        // Standalone BpToggleGroupItem renders safely without a parent BpToggleGroup.
        using (var standalone = TestRenderer.Render(new BpToggleGroupItem
        {
            Value = "solo",
            ChildContent = new Slot("Solo"),
        }))
        {
            var solo = standalone.Find("[data-slot=toggle-group-item]");
            await Assert.That(solo.Tag).IsEqualTo("button");
            await Assert.That(solo.GetAttribute("data-state")).IsEqualTo("off");
            await Assert.That(solo.GetAttribute("aria-pressed")).IsEqualTo("false");
            standalone.Click(solo);
            await Assert.That(solo.GetAttribute("data-state")).IsEqualTo("off");
        }
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var pressed = new Signal<bool>(true);
        var selected = new Signal<string?>("first");

        using var view = TestRenderer.Render(new ToggleHost(visible, () => Div(
            new BpToggle { Pressed = pressed, ChildContent = new Slot("Pin") }.Render(),
            new BpToggleGroup
            {
                Variant = "outline",
                Value = selected,
                ChildContent = new Slot(() => Spread(
                    new BpToggleGroupItem { Value = "first", ChildContent = new Slot("First") },
                    new BpToggleGroupItem { Value = "second", ChildContent = new Slot("Second") })),
            }.Render())));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=toggle]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=toggle-group]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=toggle-group-item]").Count).IsEqualTo(2);
            await Assert.That(view.Find("[data-slot=toggle]").GetAttribute("data-state")).IsEqualTo("on");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=toggle]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=toggle-group]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=toggle-group-item]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
