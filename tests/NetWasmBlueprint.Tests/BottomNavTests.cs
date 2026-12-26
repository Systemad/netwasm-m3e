using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class BottomNavTests
{
    [Test]
    public async Task DefaultBottomNavRendersNavLandmarkNormalizesUnknownInputsAndSupportsUncontrolledSelection()
    {
        var changes = new List<string>();
        var savedClicks = 0;

        using var view = TestRenderer.Render(new BottomNav
        {
            DefaultValue = "home",
            Variant = "unknown-variant",
            Position = "unknown-position",
            OnValueChange = v => changes.Add(v),
            ChildContent = new Slot(() => Spread(
                new BottomNavItem { Value = "home", Label = "Home", Attributes = [Attr("data-testid", "item-home")] },
                new BottomNavItem
                {
                    Value = "saved",
                    Label = "Saved",
                    OnClick = () => savedClicks++,
                    Attributes = [Attr("data-testid", "item-saved")],
                })),
        });

        var nav = view.Find("[data-slot=bottom-nav]");
        var home = view.Find("[data-testid=item-home]");
        var saved = view.Find("[data-testid=item-saved]");
        var cls = nav.GetAttribute("class") ?? "";

        await Assert.That(nav.Tag).IsEqualTo("nav");
        await Assert.That(nav.GetAttribute("aria-label")).IsEqualTo("Bottom navigation");
        await Assert.That(nav.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(nav.GetAttribute("data-position")).IsEqualTo("fixed");
        await Assert.That(nav.GetAttribute("data-show-labels")).IsEqualTo("true");
        await Assert.That(cls).Contains("fixed inset-x-0 bottom-0");
        await Assert.That(cls).Contains("pb-[env(safe-area-inset-bottom)]");

        await Assert.That(home.Tag).IsEqualTo("button");
        await Assert.That(home.GetAttribute("type")).IsEqualTo("button");
        await Assert.That(home.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(home.GetAttribute("aria-pressed")).IsEqualTo("true");
        await Assert.That(home.GetAttribute("aria-current")).IsNull();

        await Assert.That(saved.GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(saved.GetAttribute("aria-pressed")).IsEqualTo("false");

        view.Click(saved);
        await Assert.That(home.GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(home.GetAttribute("aria-pressed")).IsEqualTo("false");
        await Assert.That(saved.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(saved.GetAttribute("aria-pressed")).IsEqualTo("true");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo("saved");
        await Assert.That(savedClicks).IsEqualTo(1);

        // Clicking an already-active item invokes OnClick again but does not re-fire OnValueChange.
        view.Click(saved);
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(savedClicks).IsEqualTo(2);
    }

    [Test]
    public async Task ControlledValueSyncsUserClicksAndExternalSignalUpdates()
    {
        var active = new Signal<string?>("inbox");
        var changes = new List<string>();

        using var view = TestRenderer.Render(new BottomNav
        {
            Value = active,
            Position = "static",
            OnValueChange = v => changes.Add(v),
            ChildContent = new Slot(() => Spread(
                new BottomNavItem { Value = "inbox", Label = "Inbox", Attributes = [Attr("data-testid", "tab-inbox")] },
                new BottomNavItem { Value = "search", Label = "Search", Attributes = [Attr("data-testid", "tab-search")] },
                new BottomNavItem { Value = "profile", Label = "Profile", Attributes = [Attr("data-testid", "tab-profile")] })),
        });

        var inbox = view.Find("[data-testid=tab-inbox]");
        var search = view.Find("[data-testid=tab-search]");
        var profile = view.Find("[data-testid=tab-profile]");

        await Assert.That(inbox.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(search.GetAttribute("data-state")).IsEqualTo("inactive");

        // User click updates controlled signal and fires OnValueChange.
        view.Click(search);
        await Assert.That(active.Value).IsEqualTo("search");
        await Assert.That(search.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(inbox.GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo("search");

        // External write updates UI without firing OnValueChange.
        active.Value = "profile";
        await Assert.That(profile.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(search.GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(changes.Count).IsEqualTo(1);
    }

    [Test]
    public async Task LinkItemsRenderAnchorsWithAriaCurrentAndPreventDisabledNavigation()
    {
        var active = new Signal<string?>("home");
        var disabledClicks = 0;

        using var view = TestRenderer.Render(new BottomNav
        {
            Value = active,
            Position = "static",
            Attributes = [Attr("aria-label", "Shop navigation")],
            ChildContent = new Slot(() => Spread(
                new BottomNavItem
                {
                    Value = "home",
                    Label = "Home",
                    Href = "/home",
                    Attributes = [Attr("data-testid", "link-home")],
                },
                new BottomNavItem
                {
                    Value = "orders",
                    Label = "Orders",
                    Href = "/orders",
                    Attributes = [Attr("data-testid", "link-orders")],
                },
                new BottomNavItem
                {
                    Value = "locked",
                    Label = "Locked",
                    Href = "/locked",
                    Disabled = true,
                    OnClick = () => disabledClicks++,
                    Attributes = [Attr("data-testid", "link-locked")],
                },
                new BottomNavItem
                {
                    Value = "disabled-btn",
                    Label = "Disabled Button",
                    Disabled = true,
                    OnClick = () => disabledClicks++,
                    Attributes = [Attr("data-testid", "btn-disabled")],
                })),
        });

        var nav = view.Find("[data-slot=bottom-nav]");
        var home = view.Find("[data-testid=link-home]");
        var orders = view.Find("[data-testid=link-orders]");
        var locked = view.Find("[data-testid=link-locked]");
        var disabledBtn = view.Find("[data-testid=btn-disabled]");

        await Assert.That(nav.GetAttribute("aria-label")).IsEqualTo("Shop navigation");

        await Assert.That(home.Tag).IsEqualTo("a");
        await Assert.That(home.GetAttribute("href")).IsEqualTo("/home");
        await Assert.That(home.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(home.GetAttribute("aria-current")).IsEqualTo("page");
        await Assert.That(home.GetAttribute("aria-pressed")).IsNull();

        await Assert.That(orders.Tag).IsEqualTo("a");
        await Assert.That(orders.GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(orders.GetAttribute("aria-current")).IsNull();

        await Assert.That(locked.Tag).IsEqualTo("a");
        await Assert.That(locked.GetAttribute("aria-disabled")).IsEqualTo("true");
        await Assert.That(locked.GetAttribute("tabindex")).IsEqualTo("-1");
        await Assert.That(locked.HasAttribute("data-disabled")).IsTrue();

        await Assert.That(disabledBtn.Tag).IsEqualTo("button");
        await Assert.That(disabledBtn.HasAttribute("disabled")).IsTrue();
        await Assert.That(disabledBtn.HasAttribute("data-disabled")).IsTrue();

        // Activating enabled link updates active value and aria-current.
        view.Click(orders);
        await Assert.That(active.Value).IsEqualTo("orders");
        await Assert.That(orders.GetAttribute("aria-current")).IsEqualTo("page");
        await Assert.That(home.GetAttribute("aria-current")).IsNull();

        // Clicking disabled link does not change active value or invoke OnClick.
        view.Click(locked);
        await Assert.That(active.Value).IsEqualTo("orders");
        await Assert.That(disabledClicks).IsEqualTo(0);

        // Clicking disabled button does not change active value or invoke OnClick.
        view.Click(disabledBtn);
        await Assert.That(active.Value).IsEqualTo("orders");
        await Assert.That(disabledClicks).IsEqualTo(0);
    }

    [Test]
    public async Task VariantsPositionsShowLabelsBadgesIconsAndCallerClassesRenderProperly()
    {
        var showLabels = new Signal<bool>(true);
        var variant = new Signal<string>("floating");
        var position = new Signal<string>("sticky");
        var badge = new Signal<string?>("3");

        using var view = TestRenderer.Render(new BottomNav
        {
            DefaultValue = "inbox",
            Variant = variant,
            Position = position,
            ShowLabels = showLabels,
            SafeArea = false,
            Attributes = [Class("custom-nav"), Attr("data-testid", "floating-nav")],
            ChildContent = new Slot(() => Spread(
                new BottomNavItem
                {
                    Value = "inbox",
                    Label = "Inbox",
                    Badge = badge,
                    Icon = new Slot(() => Span(Attr("data-testid", "inbox-icon"), Text("I"))),
                    Attributes = [Class("custom-item"), Attr("data-testid", "inbox-item")],
                },
                new BottomNavItem
                {
                    Value = "alerts",
                    Label = "Alerts",
                    Icon = new Slot(() => Span(Text("A"))),
                    BadgeContent = new Slot(() => Span(Attr("data-testid", "dot-badge"), Text("!"))),
                    Attributes = [Attr("data-testid", "alerts-item")],
                })),
        });

        var nav = view.Find("[data-testid=floating-nav]");
        var inboxItem = view.Find("[data-testid=inbox-item]");
        var inboxLabel = inboxItem.Find("[data-slot=bottom-nav-label]");
        var inboxBadge = inboxItem.Find("[data-slot=bottom-nav-badge]");

        await Assert.That(nav.GetAttribute("data-variant")).IsEqualTo("floating");
        await Assert.That(nav.GetAttribute("data-position")).IsEqualTo("sticky");
        await Assert.That(nav.GetAttribute("data-show-labels")).IsEqualTo("true");
        await Assert.That(nav.GetAttribute("class")).Contains("rounded-2xl");
        await Assert.That(nav.GetAttribute("class")).Contains("sticky");
        await Assert.That(nav.GetAttribute("class")).Contains("custom-nav");
        await Assert.That(nav.GetAttribute("class")).DoesNotContain("safe-area-inset-bottom");

        await Assert.That(inboxItem.GetAttribute("class")).Contains("custom-item");
        await Assert.That(inboxItem.GetAttribute("class")).Contains("min-h-[56px]");
        await Assert.That(inboxLabel.Text).IsEqualTo("Inbox");
        await Assert.That(inboxLabel.GetAttribute("class")).DoesNotContain("sr-only");
        await Assert.That(inboxBadge.Text).IsEqualTo("3");
        await Assert.That(view.Find("[data-testid=dot-badge]").Text).IsEqualTo("!");

        // Toggling ShowLabels switches labels to sr-only while retaining accessible text.
        showLabels.Value = false;
        await Assert.That(nav.GetAttribute("data-show-labels")).IsEqualTo("false");
        await Assert.That(inboxLabel.GetAttribute("class")).Contains("sr-only");
        await Assert.That(inboxLabel.Text).IsEqualTo("Inbox");

        // Clearing reactive badge unmounts the badge element without remounting the icon.
        badge.Value = "   ";
        await Assert.That(inboxItem.FindAll("[data-slot=bottom-nav-badge]").Count).IsEqualTo(0);
        await Assert.That(view.Find("[data-testid=inbox-icon]").Text).IsEqualTo("I");

        variant.Value = "default";
        position.Value = "static";
        await Assert.That(nav.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(nav.GetAttribute("data-position")).IsEqualTo("static");
        await Assert.That(nav.GetAttribute("class")).Contains("border-t");
        await Assert.That(nav.GetAttribute("class")).Contains("relative");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var active = new Signal<string?>("home");

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new BottomNav
        {
            Value = active,
            Position = "static",
            ChildContent = new Slot(() => Spread(
                new BottomNavItem { Value = "home", Label = "Home", Attributes = [Attr("data-testid", "cycle-home")] },
                new BottomNavItem { Value = "search", Label = "Search", Attributes = [Attr("data-testid", "cycle-search")] })),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=bottom-nav]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=bottom-nav-item]").Count).IsEqualTo(2);

            if (i == 19)
            {
                view.Click(view.Find("[data-testid=cycle-search]"));
            }

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=bottom-nav]").Count).IsEqualTo(0);
        }

        await Assert.That(active.Value).IsEqualTo("search");
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Div(When(() => visible.Value, child));
    }
}
