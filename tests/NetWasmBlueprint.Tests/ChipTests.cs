using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class ChipTests
{
    [Test]
    public async Task StaticChipRendersNonInteractiveSpanAndNormalizesUnknownVariantAndSize()
    {
        using var view = TestRenderer.Render(new ChipSet
        {
            Attributes = [Attr("aria-label", "Tags"), Class("gap-3")],
            ChildContent = new Slot(() => new Chip
            {
                Variant = "unknown-variant",
                Size = "unknown-size",
                Attributes = [Attr("data-testid", "static-chip"), Class("custom-chip")],
                ChildContent = new Slot("Design"),
            }),
        });

        var set = view.Find("[data-slot=chip-set]");
        var chip = view.Find("[data-testid=static-chip]");

        await Assert.That(set.Tag).IsEqualTo("div");
        await Assert.That(set.GetAttribute("role")).IsEqualTo("group");
        await Assert.That(set.GetAttribute("aria-label")).IsEqualTo("Tags");
        await Assert.That(set.GetAttribute("class")).Contains("flex-wrap");
        await Assert.That(set.GetAttribute("class")).Contains("gap-3");

        await Assert.That(chip.Tag).IsEqualTo("span");
        await Assert.That(chip.GetAttribute("data-slot")).IsEqualTo("chip");
        await Assert.That(chip.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(chip.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(chip.GetAttribute("data-state")).IsEqualTo("unselected");
        await Assert.That(chip.HasAttribute("data-disabled")).IsFalse();
        await Assert.That(chip.GetAttribute("class")).Contains("custom-chip");
        await Assert.That(chip.FindAll("button").Count).IsEqualTo(0);
        await Assert.That(chip.Text).IsEqualTo("Design");
    }

    [Test]
    public async Task VariantsAndSizesEmitExpectedClasses()
    {
        var cases = new (string Variant, string Size, bool Selected, string ExpectedVariantClass, string ExpectedSizeClass)[]
        {
            ("default", "sm", false, "bg-secondary", "h-6"),
            ("default", "default", true, "bg-primary", "h-8"),
            ("secondary", "lg", false, "bg-muted", "h-10"),
            ("secondary", "default", true, "bg-primary/15", "h-8"),
            ("outline", "default", false, "border-input", "h-8"),
            ("outline", "default", true, "bg-accent", "h-8"),
            ("destructive", "sm", false, "bg-destructive/10", "h-6"),
            ("destructive", "lg", true, "bg-destructive", "h-10"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new Chip
            {
                Variant = item.Variant,
                Size = item.Size,
                DefaultSelected = item.Selected,
                ChildContent = new Slot("Tag"),
            });

            var chip = view.Find("[data-slot=chip]");
            var cls = chip.GetAttribute("class") ?? "";

            await Assert.That(chip.GetAttribute("data-variant")).IsEqualTo(item.Variant);
            await Assert.That(chip.GetAttribute("data-size")).IsEqualTo(item.Size);
            await Assert.That(chip.GetAttribute("data-state")).IsEqualTo(item.Selected ? "selected" : "unselected");
            await Assert.That(cls).Contains(item.ExpectedVariantClass);
            await Assert.That(cls).Contains(item.ExpectedSizeClass);
        }
    }

    [Test]
    public async Task SelectableAndDismissibleChipRendersSiblingButtonsWithoutNesting()
    {
        var selectedChanges = new List<bool>();
        var dismissCount = 0;

        using var view = TestRenderer.Render(new Chip
        {
            Selectable = true,
            DefaultSelected = true,
            Dismissible = true,
            DismissAriaLabel = "Remove filter",
            OnSelectedChange = s => selectedChanges.Add(s),
            OnDismiss = () => dismissCount++,
            Icon = new Slot(() => Span(Attr("data-testid", "chip-leading-icon"), Text("*"))),
            ChildContent = new Slot("Active"),
        });

        var chip = view.Find("[data-slot=chip]");
        var trigger = chip.Find("[data-slot=chip-trigger]");
        var dismiss = chip.Find("[data-slot=chip-dismiss]");

        // Both trigger and dismiss are buttons, and neither contains a nested button.
        await Assert.That(trigger.Tag).IsEqualTo("button");
        await Assert.That(trigger.GetAttribute("type")).IsEqualTo("button");
        await Assert.That(trigger.GetAttribute("aria-pressed")).IsEqualTo("true");
        await Assert.That(trigger.FindAll("button").Count).IsEqualTo(0);
        await Assert.That(trigger.Find("[data-testid=chip-leading-icon]").Text).IsEqualTo("*");

        await Assert.That(dismiss.Tag).IsEqualTo("button");
        await Assert.That(dismiss.GetAttribute("type")).IsEqualTo("button");
        await Assert.That(dismiss.GetAttribute("aria-label")).IsEqualTo("Remove filter");
        await Assert.That(dismiss.FindAll("button").Count).IsEqualTo(0);
        await Assert.That(dismiss.FindAll("svg").Count).IsEqualTo(1);
        await Assert.That(chip.FindAll("button").Count).IsEqualTo(2);

        // Clicking trigger toggles selection without triggering dismiss.
        view.Click(trigger);
        await Assert.That(chip.GetAttribute("data-state")).IsEqualTo("unselected");
        await Assert.That(trigger.GetAttribute("aria-pressed")).IsEqualTo("false");
        await Assert.That(selectedChanges.Count).IsEqualTo(1);
        await Assert.That(selectedChanges[0]).IsFalse();
        await Assert.That(dismissCount).IsEqualTo(0);

        // Clicking dismiss invokes OnDismiss without toggling selection.
        view.Click(dismiss);
        await Assert.That(dismissCount).IsEqualTo(1);
        await Assert.That(chip.GetAttribute("data-state")).IsEqualTo("unselected");
        await Assert.That(selectedChanges.Count).IsEqualTo(1);
    }

    [Test]
    public async Task ControlledSelectionAndDisabledStateWorkAsExpected()
    {
        var selected = new Signal<bool>(false);
        var disabled = new Signal<bool>(false);
        var changes = new List<bool>();
        var dismissCount = 0;

        using var view = TestRenderer.Render(new Chip
        {
            Selectable = true,
            Selected = selected,
            Dismissible = true,
            Disabled = disabled,
            OnSelectedChange = s => changes.Add(s),
            OnDismiss = () => dismissCount++,
            ChildContent = new Slot("Controlled"),
        });

        var chip = view.Find("[data-slot=chip]");
        var trigger = chip.Find("[data-slot=chip-trigger]");
        var dismiss = chip.Find("[data-slot=chip-dismiss]");

        await Assert.That(chip.GetAttribute("data-state")).IsEqualTo("unselected");
        await Assert.That(dismiss.GetAttribute("aria-label")).IsEqualTo("Remove");

        view.Click(trigger);
        await Assert.That(selected.Value).IsTrue();
        await Assert.That(chip.GetAttribute("data-state")).IsEqualTo("selected");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsTrue();

        // External signal update syncs UI without firing OnSelectedChange.
        selected.Value = false;
        await Assert.That(chip.GetAttribute("data-state")).IsEqualTo("unselected");
        await Assert.That(changes.Count).IsEqualTo(1);

        // Disabled blocks both selection and dismissal.
        disabled.Value = true;
        await Assert.That(chip.HasAttribute("data-disabled")).IsTrue();
        await Assert.That(trigger.HasAttribute("disabled")).IsTrue();
        await Assert.That(dismiss.HasAttribute("disabled")).IsTrue();

        view.Click(trigger);
        view.Click(dismiss);
        await Assert.That(selected.Value).IsFalse();
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(dismissCount).IsEqualTo(0);
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var selected = new Signal<bool>(false);

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new ChipSet
        {
            ChildContent = new Slot(() => new Chip
            {
                Selectable = true,
                Selected = selected,
                Dismissible = true,
                ChildContent = new Slot("Cycle"),
            }),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=chip]").Count).IsEqualTo(1);

            if (i == 19)
            {
                view.Click(view.Find("[data-slot=chip-trigger]"));
            }

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=chip]").Count).IsEqualTo(0);
        }

        await Assert.That(selected.Value).IsTrue();
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Div(When(() => visible.Value, child));
    }
}
