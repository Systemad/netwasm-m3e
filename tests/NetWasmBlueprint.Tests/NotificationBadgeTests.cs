using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class NotificationBadgeTests
{
    [Test]
    public async Task CountAndOverflowDisplayWithRtlLogicalPositioningAndAccessibleStatus()
    {
        var count = new Signal<int?>(4);

        using var view = TestRenderer.Render(new NotificationBadge
        {
            Count = count,
            Max = 99,
            Attributes = [Attr("data-testid", "notif-root"), Class("my-2")],
            ChildContent = new Slot(() => Span(Attr("data-testid", "wrapped-child"), Text("Inbox"))),
        });

        var root = view.Find("[data-testid=notif-root]");
        var indicator = view.Find("[data-slot=notification-badge-indicator]");
        var indicatorClass = indicator.GetAttribute("class") ?? "";

        await Assert.That(root.Tag).IsEqualTo("span");
        await Assert.That(root.GetAttribute("data-slot")).IsEqualTo("notification-badge");
        await Assert.That(root.GetAttribute("data-variant")).IsEqualTo("destructive");
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("visible");
        await Assert.That(root.GetAttribute("class")).Contains("relative");
        await Assert.That(root.GetAttribute("class")).Contains("inline-flex");
        await Assert.That(root.GetAttribute("class")).Contains("my-2");
        await Assert.That(view.Find("[data-testid=wrapped-child]").Text).IsEqualTo("Inbox");

        await Assert.That(indicator.Tag).IsEqualTo("span");
        await Assert.That(indicator.GetAttribute("role")).IsEqualTo("status");
        await Assert.That(indicator.GetAttribute("aria-label")).IsEqualTo("4 notifications");
        await Assert.That(indicator.Text).IsEqualTo("4");
        await Assert.That(indicatorClass).Contains("top-0");
        await Assert.That(indicatorClass).Contains("end-0");
        await Assert.That(indicatorClass).Contains("-translate-y-1/2");
        await Assert.That(indicatorClass).Contains("translate-x-1/2");
        await Assert.That(indicatorClass).Contains("rtl:-translate-x-1/2");
        await Assert.That(indicatorClass).Contains("bg-destructive");

        // Overflow displays Max+ while preserving the full count in aria-label.
        count.Value = 128;
        await Assert.That(indicator.Text).IsEqualTo("99+");
        await Assert.That(indicator.GetAttribute("aria-label")).IsEqualTo("128 notifications");

        // Singular notification grammar.
        count.Value = 1;
        await Assert.That(indicator.Text).IsEqualTo("1");
        await Assert.That(indicator.GetAttribute("aria-label")).IsEqualTo("1 notification");

        // Zero hides by default without unmounting wrapped child.
        count.Value = 0;
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("hidden");
        await Assert.That(view.FindAll("[data-slot=notification-badge-indicator]").Count).IsEqualTo(0);
        await Assert.That(view.Find("[data-testid=wrapped-child]").Text).IsEqualTo("Inbox");
    }

    [Test]
    public async Task DotShowZeroHiddenLabelAndVariantsWorkReactively()
    {
        var count = new Signal<int?>(0);
        var dot = new Signal<bool>(false);
        var showZero = new Signal<bool>(false);
        var hidden = new Signal<bool>(false);
        var variant = new Signal<string>("default");
        var label = new Signal<string?>(null);

        using var view = TestRenderer.Render(new NotificationBadge
        {
            Count = count,
            Dot = dot,
            ShowZero = showZero,
            Hidden = hidden,
            Variant = variant,
            Label = label,
            ChildContent = new Slot(() => Span(Text("Bell"))),
        });

        var root = view.Find("[data-slot=notification-badge]");
        await Assert.That(root.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("hidden");
        await Assert.That(view.FindAll("[data-slot=notification-badge-indicator]").Count).IsEqualTo(0);

        // Enabling ShowZero reveals "0".
        showZero.Value = true;
        var indicator = view.Find("[data-slot=notification-badge-indicator]");
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("visible");
        await Assert.That(indicator.Text).IsEqualTo("0");
        await Assert.That(indicator.GetAttribute("class")).Contains("bg-primary");

        // Custom text Label overrides numeric display.
        label.Value = "NEW";
        variant.Value = "secondary";
        await Assert.That(indicator.Text).IsEqualTo("NEW");
        await Assert.That(indicator.GetAttribute("aria-label")).IsEqualTo("NEW");
        await Assert.That(indicator.GetAttribute("class")).Contains("bg-secondary");

        // Dot mode displays compact dot with empty text and unread aria-label.
        dot.Value = true;
        await Assert.That(indicator.GetAttribute("data-dot")).IsEqualTo("true");
        await Assert.That(indicator.GetAttribute("aria-label")).IsEqualTo("Unread notifications");
        await Assert.That(indicator.Text).IsEqualTo("");
        await Assert.That(indicator.GetAttribute("class")).Contains("size-2.5");

        // Hidden suppresses indicator even when Dot is true.
        hidden.Value = true;
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("hidden");
        await Assert.That(view.FindAll("[data-slot=notification-badge-indicator]").Count).IsEqualTo(0);

        // Unknown variant falls back to destructive.
        hidden.Value = false;
        variant.Value = "unknown-variant";
        await Assert.That(root.GetAttribute("data-variant")).IsEqualTo("destructive");
        await Assert.That(view.Find("[data-slot=notification-badge-indicator]").GetAttribute("class")).Contains("bg-destructive");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var count = new Signal<int?>(5);

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new NotificationBadge
        {
            Count = count,
            ChildContent = new Slot(() => Span(Text("Mail"))),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=notification-badge]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=notification-badge-indicator]").Text).IsEqualTo("5");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=notification-badge]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Div(When(() => visible.Value, child));
    }
}
