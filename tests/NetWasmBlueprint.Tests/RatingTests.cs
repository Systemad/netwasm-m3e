using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class RatingTests
{
    [Test]
    public async Task DefaultRatingRendersRadiogroupWithFiveInlineSvgStars()
    {
        using var view = TestRenderer.Render(new Rating());

        var group = view.Find("[data-slot=rating]");
        var items = view.FindAll("[data-slot=rating-item]");
        var icons = view.FindAll("[data-slot=rating-icon]");

        await Assert.That(group.Tag).IsEqualTo("div");
        await Assert.That(group.GetAttribute("role")).IsEqualTo("radiogroup");
        await Assert.That(group.GetAttribute("aria-label")).IsEqualTo("Rating");
        await Assert.That(group.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(group.GetAttribute("data-state")).IsEqualTo("empty");
        await Assert.That(group.GetAttribute("data-value")).IsEqualTo("0");
        await Assert.That(group.GetAttribute("data-max")).IsEqualTo("5");

        await Assert.That(items.Count).IsEqualTo(5);
        await Assert.That(icons.Count).IsEqualTo(5);

        for (var i = 0; i < items.Count; i++)
        {
            await Assert.That(items[i].Tag).IsEqualTo("button");
            await Assert.That(items[i].GetAttribute("type")).IsEqualTo("button");
            await Assert.That(items[i].GetAttribute("role")).IsEqualTo("radio");
            await Assert.That(items[i].GetAttribute("aria-checked")).IsEqualTo("false");
            await Assert.That(items[i].GetAttribute("data-state")).IsEqualTo("inactive");
            await Assert.That(items[i].GetAttribute("tabindex")).IsEqualTo(i == 0 ? "0" : "-1");
            await Assert.That(icons[i].Tag).IsEqualTo("svg");
            await Assert.That(icons[i].GetAttribute("fill")).IsEqualTo("none");
            await Assert.That(icons[i].GetAttribute("class")).Contains("size-6");
        }
    }

    [Test]
    public async Task MaxClampingAndSizeVariantsWorkCleanly()
    {
        var maxCases = new (int Input, int Expected)[]
        {
            (-5, 1),
            (0, 1),
            (3, 3),
            (10, 10),
            (25, 10),
        };

        foreach (var item in maxCases)
        {
            using var view = TestRenderer.Render(new Rating { Max = item.Input });
            await Assert.That(view.Find("[data-slot=rating]").GetAttribute("data-max")).IsEqualTo(item.Expected.ToString());
            await Assert.That(view.FindAll("[data-slot=rating-item]").Count).IsEqualTo(item.Expected);
        }

        var sizeCases = new (string Input, string Normalized, string SizeClass)[]
        {
            ("sm", "sm", "size-4"),
            ("default", "default", "size-6"),
            ("lg", "lg", "size-8"),
            ("unknown", "default", "size-6"),
        };

        foreach (var item in sizeCases)
        {
            using var view = TestRenderer.Render(new Rating { Size = item.Input });
            await Assert.That(view.Find("[data-slot=rating]").GetAttribute("data-size")).IsEqualTo(item.Normalized);
            await Assert.That(view.Find("[data-slot=rating-icon]").GetAttribute("class")).Contains(item.SizeClass);
        }
    }

    [Test]
    public async Task ClickSelectsAndAllowClearControlsReclickBehavior()
    {
        var allowClear = new Signal<bool>(true);
        var changes = new List<int>();

        using var view = TestRenderer.Render(new Rating
        {
            DefaultValue = 2,
            AllowClear = allowClear,
            OnValueChange = v => changes.Add(v),
        });

        var group = view.Find("[data-slot=rating]");
        var items = view.FindAll("[data-slot=rating-item]");
        var icons = view.FindAll("[data-slot=rating-icon]");

        await Assert.That(group.GetAttribute("data-state")).IsEqualTo("filled");
        await Assert.That(items[1].GetAttribute("aria-checked")).IsEqualTo("true");
        await Assert.That(icons[0].GetAttribute("fill")).IsEqualTo("currentColor");
        await Assert.That(icons[1].GetAttribute("fill")).IsEqualTo("currentColor");
        await Assert.That(icons[2].GetAttribute("fill")).IsEqualTo("none");

        // Click 4th star selects 4.
        view.Click(items[3]);
        await Assert.That(group.GetAttribute("data-value")).IsEqualTo("4");
        await Assert.That(items[3].GetAttribute("aria-checked")).IsEqualTo("true");
        await Assert.That(items[3].GetAttribute("tabindex")).IsEqualTo("0");
        await Assert.That(items[1].GetAttribute("tabindex")).IsEqualTo("-1");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo(4);

        // Re-clicking active star clears to 0 when AllowClear is true.
        view.Click(items[3]);
        await Assert.That(group.GetAttribute("data-value")).IsEqualTo("0");
        await Assert.That(group.GetAttribute("data-state")).IsEqualTo("empty");
        await Assert.That(items[3].GetAttribute("aria-checked")).IsEqualTo("false");
        await Assert.That(changes.Count).IsEqualTo(2);
        await Assert.That(changes[1]).IsEqualTo(0);

        // When AllowClear is false, re-clicking active star keeps the value.
        allowClear.Value = false;
        view.Click(items[2]);
        await Assert.That(group.GetAttribute("data-value")).IsEqualTo("3");
        await Assert.That(changes.Count).IsEqualTo(3);

        view.Click(items[2]);
        await Assert.That(group.GetAttribute("data-value")).IsEqualTo("3");
        await Assert.That(changes.Count).IsEqualTo(3);
    }

    [Test]
    public async Task ControlledSignalAndKeyboardNavigationUpdateValueAndFocus()
    {
        var value = new Signal<int>(2);
        var allowClear = new Signal<bool>(true);
        var changes = new List<int>();

        using var view = TestRenderer.Render(new Rating
        {
            Value = value,
            Max = 5,
            AllowClear = allowClear,
            OnValueChange = v => changes.Add(v),
        });

        var items = view.FindAll("[data-slot=rating-item]");

        // ArrowRight increments and moves focus.
        view.KeyDown(items[1], "ArrowRight");
        await Assert.That(value.Value).IsEqualTo(3);
        await Assert.That(view.Focused).IsEqualTo(items[2]);

        // ArrowUp increments.
        view.KeyDown(items[2], "ArrowUp");
        await Assert.That(value.Value).IsEqualTo(4);
        await Assert.That(view.Focused).IsEqualTo(items[3]);

        // End jumps to Max.
        view.KeyDown(items[3], "End");
        await Assert.That(value.Value).IsEqualTo(5);
        await Assert.That(view.Focused).IsEqualTo(items[4]);

        // Home jumps to 1.
        view.KeyDown(items[4], "Home");
        await Assert.That(value.Value).IsEqualTo(1);
        await Assert.That(view.Focused).IsEqualTo(items[0]);

        // ArrowLeft from 1 clears to 0 when AllowClear is true.
        view.KeyDown(items[0], "ArrowLeft");
        await Assert.That(value.Value).IsEqualTo(0);

        // ArrowDown from 0 stays 0.
        var countBefore = changes.Count;
        view.KeyDown(items[0], "ArrowDown");
        await Assert.That(value.Value).IsEqualTo(0);
        await Assert.That(changes.Count).IsEqualTo(countBefore);

        // With AllowClear false, ArrowDown stops at 1.
        allowClear.Value = false;
        value.Value = 2;
        view.KeyDown(items[1], "ArrowDown");
        await Assert.That(value.Value).IsEqualTo(1);
        view.KeyDown(items[0], "ArrowDown");
        await Assert.That(value.Value).IsEqualTo(1);

        // Modified keys (e.g. Alt+ArrowRight) are ignored.
        view.KeyDown(items[0], "ArrowRight", EventModifiers.Alt);
        await Assert.That(value.Value).IsEqualTo(1);
    }

    [Test]
    public async Task ReadOnlyDisabledAndAttributeForwardingWorkCleanly()
    {
        var value = new Signal<int>(3);
        var readOnly = new Signal<bool>(true);
        var disabled = new Signal<bool>(false);
        var changes = new List<int>();

        using var view = TestRenderer.Render(new Rating
        {
            Value = value,
            ReadOnly = readOnly,
            Disabled = disabled,
            AriaLabel = "Customer review score",
            OnValueChange = v => changes.Add(v),
            Attributes = [Attr("data-testid", "review-rating"), Class("gap-2")],
        });

        var group = view.Find("[data-testid=review-rating]");
        var items = view.FindAll("[data-slot=rating-item]");

        await Assert.That(group.GetAttribute("aria-label")).IsEqualTo("Customer review score");
        await Assert.That(group.GetAttribute("aria-readonly")).IsEqualTo("true");
        await Assert.That(group.GetAttribute("data-readonly")).IsEqualTo("true");
        await Assert.That(group.GetAttribute("class")).Contains("gap-2");

        // ReadOnly blocks click and keyboard changes.
        view.Click(items[4]);
        view.KeyDown(items[2], "ArrowRight");
        view.KeyDown(items[2], "End");
        await Assert.That(value.Value).IsEqualTo(3);
        await Assert.That(changes.Count).IsEqualTo(0);

        // Disabled blocks interaction and sets disabled / tabindex=-1 on buttons.
        readOnly.Value = false;
        disabled.Value = true;
        await Assert.That(group.GetAttribute("aria-readonly")).IsNull();
        await Assert.That(group.GetAttribute("aria-disabled")).IsEqualTo("true");
        await Assert.That(group.GetAttribute("data-disabled")).IsEqualTo("true");
        await Assert.That(items[0].HasAttribute("disabled")).IsTrue();
        await Assert.That(items[2].GetAttribute("tabindex")).IsEqualTo("-1");

        view.Click(items[4]);
        view.KeyDown(items[2], "ArrowRight");
        await Assert.That(value.Value).IsEqualTo(3);
        await Assert.That(changes.Count).IsEqualTo(0);

        // Re-enabling restores interactivity.
        disabled.Value = false;
        view.Click(items[4]);
        await Assert.That(value.Value).IsEqualTo(5);
        await Assert.That(changes.Count).IsEqualTo(1);
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var value = new Signal<int>(4);

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new Rating
        {
            Value = value,
            Max = 5,
            AriaLabel = "Lifecycle rating",
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=rating]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=rating-item]").Count).IsEqualTo(5);
            await Assert.That(view.Find("[data-slot=rating]").GetAttribute("data-value")).IsEqualTo("4");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=rating]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
