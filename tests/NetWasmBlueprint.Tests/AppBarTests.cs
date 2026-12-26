using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class AppBarTests
{
    [Test]
    public async Task DefaultAppBarRendersHeaderNormalizesUnknownValuesAndOmitsOptionalParts()
    {
        using var view = TestRenderer.Render(new AppBar
        {
            Title = "Inbox",
            Position = "unknown-pos",
            Variant = "unknown-variant",
        });

        var root = view.Find("[data-slot=app-bar]");
        var title = view.Find("[data-slot=app-bar-title]");
        var cls = root.GetAttribute("class") ?? "";

        await Assert.That(root.Tag).IsEqualTo("header");
        await Assert.That(root.GetAttribute("data-position")).IsEqualTo("sticky");
        await Assert.That(root.GetAttribute("data-variant")).IsEqualTo("default");
        await Assert.That(cls).Contains("sticky");
        await Assert.That(cls).Contains("top-0");
        await Assert.That(cls).Contains("border-b");
        await Assert.That(cls).Contains("bg-background");
        await Assert.That(cls).Contains("pt-[env(safe-area-inset-top)]");
        await Assert.That(title.Text).IsEqualTo("Inbox");
        await Assert.That(title.GetAttribute("class")).Contains("truncate");
        await Assert.That(view.FindAll("[data-slot=app-bar-subtitle]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=app-bar-back]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=app-bar-leading]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=app-bar-actions]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=app-bar-content]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task PositionAndVariantCombinationsEmitExpectedClassesAndAttributes()
    {
        var positionCases = new (string Input, string Normalized, string ExpectedClass)[]
        {
            ("sticky", "sticky", "sticky top-0"),
            ("fixed", "fixed", "fixed inset-x-0 top-0"),
            ("static", "static", "relative"),
        };

        foreach (var item in positionCases)
        {
            using var view = TestRenderer.Render(new AppBar
            {
                Title = "Pos " + item.Input,
                Position = item.Input,
                SafeArea = false,
            });

            var root = view.Find("[data-slot=app-bar]");
            var cls = root.GetAttribute("class") ?? "";

            await Assert.That(root.GetAttribute("data-position")).IsEqualTo(item.Normalized);
            await Assert.That(cls).Contains(item.ExpectedClass);
            await Assert.That(cls).DoesNotContain("safe-area-inset-top");
        }

        var variantCases = new (string Input, string Normalized, string ExpectedClass)[]
        {
            ("default", "default", "border-b"),
            ("bordered", "bordered", "bg-card"),
            ("elevated", "elevated", "shadow-md"),
            ("transparent", "transparent", "bg-transparent"),
        };

        foreach (var item in variantCases)
        {
            using var view = TestRenderer.Render(new AppBar
            {
                Title = "Var " + item.Input,
                Variant = item.Input,
            });

            var root = view.Find("[data-slot=app-bar]");
            await Assert.That(root.GetAttribute("data-variant")).IsEqualTo(item.Normalized);
            await Assert.That(root.GetAttribute("class")).Contains(item.ExpectedClass);
        }
    }

    [Test]
    public async Task BackButtonInvokesOnBackHasRtlArrowAndResolvesAriaLabel()
    {
        var backClicks = 0;

        using var view = TestRenderer.Render(new AppBar
        {
            Title = "Order #1042",
            Subtitle = "Shipped",
            ShowBackButton = true,
            BackAriaLabel = "   ",
            OnBack = () => backClicks++,
        });

        var back = view.Find("[data-slot=app-bar-back]");
        var svg = view.Find("[data-slot=app-bar-back] svg");
        var subtitle = view.Find("[data-slot=app-bar-subtitle]");

        await Assert.That(back.Tag).IsEqualTo("button");
        await Assert.That(back.GetAttribute("type")).IsEqualTo("button");
        await Assert.That(back.GetAttribute("aria-label")).IsEqualTo("Go back");
        await Assert.That(back.GetAttribute("class")).Contains("min-h-[44px]");
        await Assert.That(back.GetAttribute("class")).Contains("min-w-[44px]");
        await Assert.That(svg.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(svg.GetAttribute("class")).Contains("rtl:rotate-180");
        await Assert.That(subtitle.Text).IsEqualTo("Shipped");

        view.Click(back);
        await Assert.That(backClicks).IsEqualTo(1);
    }

    [Test]
    public async Task LeadingTitleContentActionsChildContentAndAttributesRespectPrecedence()
    {
        using var view = TestRenderer.Render(new AppBar
        {
            Title = "Ignored title",
            Subtitle = "Ignored subtitle",
            ShowBackButton = true,
            Leading = new Slot(() => Span(Attr("data-testid", "custom-leading"), Text("Menu"))),
            TitleContent = new Slot(() => H1(Attr("data-testid", "custom-title"), Text("Custom Heading"))),
            Actions = new Slot(() => Button(Attr("data-testid", "custom-action"), Text("Save"))),
            ChildContent = new Slot(() => Div(Attr("data-testid", "sub-bar"), Text("Filters"))),
            Attributes = [Class("backdrop-blur"), Attr("data-testid", "custom-app-bar"), Attr("aria-label", "Primary header")],
        });

        var root = view.Find("[data-testid=custom-app-bar]");
        await Assert.That(root.GetAttribute("aria-label")).IsEqualTo("Primary header");
        await Assert.That(root.GetAttribute("class")).Contains("backdrop-blur");
        await Assert.That(root.GetAttribute("class")).Contains("w-full");

        // Leading takes precedence over ShowBackButton.
        await Assert.That(view.Find("[data-testid=custom-leading]").Text).IsEqualTo("Menu");
        await Assert.That(view.FindAll("[data-slot=app-bar-back]").Count).IsEqualTo(0);

        // TitleContent takes precedence over Title and Subtitle.
        await Assert.That(view.Find("[data-testid=custom-title]").Tag).IsEqualTo("h1");
        await Assert.That(view.Find("[data-testid=custom-title]").Text).IsEqualTo("Custom Heading");
        await Assert.That(view.FindAll("[data-slot=app-bar-title]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=app-bar-subtitle]").Count).IsEqualTo(0);

        await Assert.That(view.Find("[data-testid=custom-action]").Text).IsEqualTo("Save");
        await Assert.That(view.Find("[data-slot=app-bar-actions]").GetAttribute("class")).Contains("shrink-0");
        await Assert.That(view.Find("[data-testid=sub-bar]").Text).IsEqualTo("Filters");
    }

    [Test]
    public async Task ReactivePropsUpdateTitleSubtitleBackButtonPositionAndVariant()
    {
        var title = new Signal<string?>("Initial");
        var subtitle = new Signal<string?>("   ");
        var showBack = new Signal<bool>(false);
        var backLabel = new Signal<string>("Back to list");
        var position = new Signal<string>("static");
        var variant = new Signal<string>("default");

        using var view = TestRenderer.Render(new AppBar
        {
            Title = title,
            Subtitle = subtitle,
            ShowBackButton = showBack,
            BackAriaLabel = backLabel,
            Position = position,
            Variant = variant,
        });

        var root = view.Find("[data-slot=app-bar]");
        await Assert.That(root.GetAttribute("data-position")).IsEqualTo("static");
        await Assert.That(view.FindAll("[data-slot=app-bar-subtitle]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=app-bar-back]").Count).IsEqualTo(0);

        title.Value = "Updated";
        subtitle.Value = "Live subtitle";
        showBack.Value = true;
        position.Value = "fixed";
        variant.Value = "elevated";

        await Assert.That(root.GetAttribute("data-position")).IsEqualTo("fixed");
        await Assert.That(root.GetAttribute("data-variant")).IsEqualTo("elevated");
        await Assert.That(root.GetAttribute("class")).Contains("shadow-md");
        await Assert.That(view.Find("[data-slot=app-bar-title]").Text).IsEqualTo("Updated");
        await Assert.That(view.Find("[data-slot=app-bar-subtitle]").Text).IsEqualTo("Live subtitle");
        await Assert.That(view.Find("[data-slot=app-bar-back]").GetAttribute("aria-label")).IsEqualTo("Back to list");

        backLabel.Value = "Return home";
        await Assert.That(view.Find("[data-slot=app-bar-back]").GetAttribute("aria-label")).IsEqualTo("Return home");

        subtitle.Value = null;
        showBack.Value = false;
        await Assert.That(view.FindAll("[data-slot=app-bar-subtitle]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=app-bar-back]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var clicks = 0;

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new AppBar
        {
            Title = "Lifecycle bar",
            Subtitle = "Cycle check",
            Position = "static",
            ShowBackButton = true,
            OnBack = () => clicks++,
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=app-bar]").Count).IsEqualTo(1);
            await Assert.That(view.Find("[data-slot=app-bar-title]").Text).IsEqualTo("Lifecycle bar");

            if (i == 19)
            {
                view.Click(view.Find("[data-slot=app-bar-back]"));
            }

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=app-bar]").Count).IsEqualTo(0);
        }

        await Assert.That(clicks).IsEqualTo(1);
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Div(When(() => visible.Value, child));
    }
}
