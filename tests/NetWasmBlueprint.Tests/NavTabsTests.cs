using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Routing;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class NavTabsTests
{
    [Test]
    public async Task DefaultNavTabsRendersSemanticNavAndNormalizesUnknownProps()
    {
        using var view = TestRenderer.Render(new NavTabs
        {
            Variant = "unknown-variant",
            Orientation = "diagonal",
            Size = "giant",
            DefaultValue = "overview",
            ChildContent = new Slot(() => Spread(
                new NavTab { Value = "overview", ChildContent = new Slot("Overview") },
                new NavTab { Value = "billing", ChildContent = new Slot("Billing") })),
        });

        var nav = view.Find("[data-slot=nav-tabs]");
        var tabs = view.FindAll("[data-slot=nav-tab]");

        await Assert.That(nav.Tag).IsEqualTo("nav");
        await Assert.That(nav.GetAttribute("aria-label")).IsEqualTo("Navigation tabs");
        await Assert.That(nav.GetAttribute("data-variant")).IsEqualTo("underline");
        await Assert.That(nav.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(nav.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(nav.GetAttribute("class")).Contains("border-b");

        await Assert.That(tabs.Count).IsEqualTo(2);
        await Assert.That(tabs[0].Tag).IsEqualTo("button");
        await Assert.That(tabs[0].GetAttribute("type")).IsEqualTo("button");
        await Assert.That(tabs[0].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(tabs[0].GetAttribute("aria-current")).IsEqualTo("page");
        await Assert.That(tabs[0].GetAttribute("class")).Contains("border-primary");
        await Assert.That(tabs[0].Text).IsEqualTo("Overview");

        await Assert.That(tabs[1].Tag).IsEqualTo("button");
        await Assert.That(tabs[1].GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(tabs[1].GetAttribute("aria-current")).IsNull();
        await Assert.That(tabs[1].GetAttribute("class")).Contains("text-muted-foreground");
        await Assert.That(tabs[1].Text).IsEqualTo("Billing");
    }

    [Test]
    public async Task VariantOrientationAndSizeCombinationsEmitExpectedLogicalClasses()
    {
        var cases = new (string Variant, string Orientation, string Size, string NavClass, string ActiveTabClass, string SizeClass)[]
        {
            ("underline", "horizontal", "sm", "border-b", "border-b-2", "text-xs"),
            ("underline", "vertical", "default", "border-s", "border-s-2", "text-sm"),
            ("pill", "horizontal", "default", "bg-muted", "bg-background", "text-sm"),
            ("pill", "vertical", "lg", "flex-col", "w-full", "text-base"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new NavTabs
            {
                Variant = item.Variant,
                Orientation = item.Orientation,
                Size = item.Size,
                DefaultValue = "first",
                ChildContent = new Slot(() => Spread(
                    new NavTab { Value = "first", ChildContent = new Slot("First") },
                    new NavTab { Value = "second", ChildContent = new Slot("Second") })),
            });

            var nav = view.Find("[data-slot=nav-tabs]");
            var activeTab = view.Find("[data-slot=nav-tab][data-state=active]");

            await Assert.That(nav.GetAttribute("data-variant")).IsEqualTo(item.Variant);
            await Assert.That(nav.GetAttribute("data-orientation")).IsEqualTo(item.Orientation);
            await Assert.That(nav.GetAttribute("data-size")).IsEqualTo(item.Size);
            await Assert.That(nav.GetAttribute("class")).Contains(item.NavClass);

            await Assert.That(activeTab.GetAttribute("data-variant")).IsEqualTo(item.Variant);
            await Assert.That(activeTab.GetAttribute("data-orientation")).IsEqualTo(item.Orientation);
            await Assert.That(activeTab.GetAttribute("data-size")).IsEqualTo(item.Size);
            await Assert.That(activeTab.GetAttribute("class")).Contains(item.ActiveTabClass);
            await Assert.That(activeTab.GetAttribute("class")).Contains(item.SizeClass);
        }
    }

    [Test]
    public async Task UncontrolledSelectionUpdatesActiveTabAndInvokesCallbacks()
    {
        var changed = new List<string>();
        var clicks = 0;

        using var view = TestRenderer.Render(new NavTabs
        {
            DefaultValue = "overview",
            OnValueChange = v => changed.Add(v),
            ChildContent = new Slot(() => Spread(
                new NavTab { Value = "overview", OnClick = () => clicks++, ChildContent = new Slot("Overview") },
                new NavTab { Value = "members", OnClick = () => clicks++, ChildContent = new Slot("Members") })),
        });

        var tabs = view.FindAll("[data-slot=nav-tab]");
        await Assert.That(tabs[0].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(tabs[1].GetAttribute("data-state")).IsEqualTo("inactive");

        // Clicking already-active tab runs OnClick but does not re-emit OnValueChange.
        view.Click(tabs[0]);
        await Assert.That(clicks).IsEqualTo(1);
        await Assert.That(changed.Count).IsEqualTo(0);

        // Clicking another tab updates active state, aria-current, and invokes OnValueChange.
        view.Click(tabs[1]);
        await Assert.That(clicks).IsEqualTo(2);
        await Assert.That(changed.Count).IsEqualTo(1);
        await Assert.That(changed[0]).IsEqualTo("members");
        await Assert.That(tabs[0].GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(tabs[0].GetAttribute("aria-current")).IsNull();
        await Assert.That(tabs[1].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(tabs[1].GetAttribute("aria-current")).IsEqualTo("page");
    }

    [Test]
    public async Task ControlledSignalSyncsTwoWayWithClicksAndExternalUpdates()
    {
        var selected = new Signal<string?>("general");
        var changes = new List<string>();

        using var view = TestRenderer.Render(new NavTabs
        {
            Variant = "pill",
            Value = selected,
            OnValueChange = v => changes.Add(v),
            ChildContent = new Slot(() => Spread(
                new NavTab { Value = "general", ChildContent = new Slot("General") },
                new NavTab { Value = "billing", ChildContent = new Slot("Billing") },
                new NavTab { Value = "security", ChildContent = new Slot("Security") })),
        });

        var tabs = view.FindAll("[data-slot=nav-tab]");
        await Assert.That(tabs[0].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(tabs[1].GetAttribute("data-state")).IsEqualTo("inactive");

        // Clicking updates the controlled signal and invokes OnValueChange.
        view.Click(tabs[1]);
        await Assert.That(selected.Value).IsEqualTo("billing");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo("billing");
        await Assert.That(tabs[1].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(tabs[1].GetAttribute("aria-current")).IsEqualTo("page");

        // External signal update changes active tab reactively without firing OnValueChange.
        selected.Value = "security";
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(tabs[1].GetAttribute("data-state")).IsEqualTo("inactive");
        await Assert.That(tabs[2].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(tabs[2].GetAttribute("aria-current")).IsEqualTo("page");
    }

    [Test]
    public async Task LinkModeRendersAnchorWithExplicitActiveAndRouterIsActiveTracking()
    {
        var history = new MemoryHistory("/settings");
        try
        {
            using var view = TestRenderer.Render(new RouterHost(history, () => new NavTabs
            {
                ChildContent = new Slot(() => Spread(
                    new NavTab { Href = "/settings", Exact = true, ChildContent = new Slot("General") },
                    new NavTab { Href = "/settings/billing", ChildContent = new Slot("Billing") },
                    new NavTab { Href = "https://example.com/docs", Active = true, ChildContent = new Slot("Docs") })),
            }.Render()));

            var tabs = view.FindAll("[data-slot=nav-tab]");
            await Assert.That(tabs.Count).IsEqualTo(3);

            await Assert.That(tabs[0].Tag).IsEqualTo("a");
            await Assert.That(tabs[0].GetAttribute("href")).IsEqualTo("/settings");
            await Assert.That(tabs[0].GetAttribute("data-state")).IsEqualTo("active");
            await Assert.That(tabs[0].GetAttribute("aria-current")).IsEqualTo("page");

            await Assert.That(tabs[1].Tag).IsEqualTo("a");
            await Assert.That(tabs[1].GetAttribute("href")).IsEqualTo("/settings/billing");
            await Assert.That(tabs[1].GetAttribute("data-state")).IsEqualTo("inactive");
            await Assert.That(tabs[1].GetAttribute("aria-current")).IsNull();

            // Explicit Active=true wins even for external URLs not matching Router.Current.
            await Assert.That(tabs[2].Tag).IsEqualTo("a");
            await Assert.That(tabs[2].GetAttribute("href")).IsEqualTo("https://example.com/docs");
            await Assert.That(tabs[2].GetAttribute("data-state")).IsEqualTo("active");
            await Assert.That(tabs[2].GetAttribute("aria-current")).IsEqualTo("page");

            // Clicking an in-app link navigates the router and updates active states reactively.
            view.Click(tabs[1]);
            await Assert.That(Router.Current!.PathName).IsEqualTo("/settings/billing");
            await Assert.That(tabs[0].GetAttribute("data-state")).IsEqualTo("inactive");
            await Assert.That(tabs[0].GetAttribute("aria-current")).IsNull();
            await Assert.That(tabs[1].GetAttribute("data-state")).IsEqualTo("active");
            await Assert.That(tabs[1].GetAttribute("aria-current")).IsEqualTo("page");
        }
        finally
        {
            Router.Reset();
        }
    }

    [Test]
    public async Task DisabledTabsBlockClickSelectionAndNavigationForBothButtonsAndLinks()
    {
        var selected = new Signal<string?>("active");
        var clicks = 0;

        var history = new MemoryHistory("/active");
        try
        {
            using var view = TestRenderer.Render(new RouterHost(history, () => new NavTabs
            {
                Value = selected,
                ChildContent = new Slot(() => Spread(
                    new NavTab { Value = "active", ChildContent = new Slot("Active") },
                    new NavTab
                    {
                        Value = "disabled-btn",
                        Disabled = true,
                        OnClick = () => clicks++,
                        ChildContent = new Slot("Locked button"),
                    },
                    new NavTab
                    {
                        Value = "disabled-link",
                        Href = "/locked",
                        Disabled = true,
                        OnClick = () => clicks++,
                        ChildContent = new Slot("Locked link"),
                    })),
            }.Render()));

            var tabs = view.FindAll("[data-slot=nav-tab]");
            var disabledBtn = tabs[1];
            var disabledLink = tabs[2];

            await Assert.That(disabledBtn.Tag).IsEqualTo("button");
            await Assert.That(disabledBtn.HasAttribute("disabled")).IsTrue();
            await Assert.That(disabledBtn.GetAttribute("data-disabled")).IsEqualTo("true");
            await Assert.That(disabledBtn.GetAttribute("class")).Contains("opacity-50");

            await Assert.That(disabledLink.Tag).IsEqualTo("a");
            await Assert.That(disabledLink.GetAttribute("aria-disabled")).IsEqualTo("true");
            await Assert.That(disabledLink.GetAttribute("tabindex")).IsEqualTo("-1");
            await Assert.That(disabledLink.GetAttribute("data-disabled")).IsEqualTo("true");
            await Assert.That(disabledLink.GetAttribute("class")).Contains("pointer-events-none");
            await Assert.That(disabledLink.GetAttribute("class")).Contains("opacity-50");

            view.Click(disabledBtn);
            view.Click(disabledLink);

            await Assert.That(clicks).IsEqualTo(0);
            await Assert.That(selected.Value).IsEqualTo("active");
            await Assert.That(Router.Current!.PathName).IsEqualTo("/active");
        }
        finally
        {
            Router.Reset();
        }
    }

    [Test]
    public async Task SlotsStandaloneUsageAndAttributeForwardingWorkAcrossReactiveUpdates()
    {
        var variant = new Signal<string>("underline");
        var orientation = new Signal<string>("horizontal");
        var size = new Signal<string>("default");
        var selected = new Signal<string?>("inbox");

        using var view = TestRenderer.Render(new NavTabs
        {
            Variant = variant,
            Orientation = orientation,
            Size = size,
            Value = selected,
            Attributes = [Attr("aria-label", "Mailbox tabs"), Attr("data-testid", "mailbox-nav"), Class("max-w-lg")],
            ChildContent = new Slot(() => Spread(
                new NavTab
                {
                    Value = "inbox",
                    Icon = new Slot(() => Span(Attr("data-testid", "inbox-icon"), "I")),
                    Badge = new Slot(() => Span(Attr("data-testid", "inbox-badge"), "12")),
                    Attributes = [Attr("data-testid", "inbox-tab"), Class("tracking-wide")],
                    ChildContent = new Slot("Inbox"),
                },
                new NavTab
                {
                    Value = "sent",
                    Href = "#sent",
                    Attributes = [Attr("data-testid", "sent-tab"), Attr("rel", "noopener"), Class("uppercase")],
                    ChildContent = new Slot("Sent"),
                })),
        });

        var nav = view.Find("[data-testid=mailbox-nav]");
        var inboxTab = view.Find("[data-testid=inbox-tab]");
        var sentTab = view.Find("[data-testid=sent-tab]");

        await Assert.That(nav.GetAttribute("aria-label")).IsEqualTo("Mailbox tabs");
        await Assert.That(nav.GetAttribute("class")).Contains("max-w-lg");
        await Assert.That(inboxTab.GetAttribute("class")).Contains("tracking-wide");
        await Assert.That(view.Find("[data-slot=nav-tab-icon]").GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(view.Find("[data-testid=inbox-icon]").Text).IsEqualTo("I");
        await Assert.That(view.Find("[data-slot=nav-tab-label]").Text).IsEqualTo("Inbox");
        await Assert.That(view.Find("[data-testid=inbox-badge]").Text).IsEqualTo("12");
        await Assert.That(sentTab.GetAttribute("rel")).IsEqualTo("noopener");
        await Assert.That(sentTab.GetAttribute("class")).Contains("uppercase");

        // Reactive context updates propagate to child tabs while keeping forwarded classes intact.
        variant.Value = "pill";
        orientation.Value = "vertical";
        size.Value = "lg";

        await Assert.That(nav.GetAttribute("data-variant")).IsEqualTo("pill");
        await Assert.That(nav.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(nav.GetAttribute("class")).Contains("max-w-lg");
        await Assert.That(inboxTab.GetAttribute("data-variant")).IsEqualTo("pill");
        await Assert.That(inboxTab.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(inboxTab.GetAttribute("data-size")).IsEqualTo("lg");
        await Assert.That(inboxTab.GetAttribute("class")).Contains("tracking-wide");
        await Assert.That(inboxTab.GetAttribute("class")).Contains("bg-background");
        await Assert.That(sentTab.GetAttribute("class")).Contains("uppercase");

        // Standalone NavTab works cleanly without a NavTabs parent.
        view.Dispose();
        using var standalone = TestRenderer.Render(new NavTab
        {
            Active = true,
            ChildContent = new Slot("Standalone"),
        });

        var solo = standalone.Find("[data-slot=nav-tab]");
        await Assert.That(solo.Tag).IsEqualTo("button");
        await Assert.That(solo.GetAttribute("data-variant")).IsEqualTo("underline");
        await Assert.That(solo.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(solo.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(solo.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(solo.GetAttribute("aria-current")).IsEqualTo("page");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var active = new Signal<string?>("first");

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new NavTabs
        {
            Variant = "pill",
            Value = active,
            ChildContent = new Slot(() => Spread(
                new NavTab { Value = "first", ChildContent = new Slot("First") },
                new NavTab { Value = "second", Href = "#second", ChildContent = new Slot("Second") })),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=nav-tabs]").Count).IsEqualTo(1);
            var tabs = view.FindAll("[data-slot=nav-tab]");
            await Assert.That(tabs.Count).IsEqualTo(2);
            await Assert.That(tabs[0].GetAttribute("data-state")).IsEqualTo("active");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=nav-tabs]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=nav-tab]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }

    private sealed class RouterHost(IHistory history, Func<Node> child) : Component
    {
        protected override Node Build()
        {
            Router.Install(history);
            return child();
        }
    }
}
