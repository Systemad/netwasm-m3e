using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class TypographyTests
{
    [Test]
    public async Task AllElevenTypographyComponentsRenderExpectedSemanticTagsSlotsAndClasses()
    {
        var cases = new (Component Component, string Tag, string Slot, string ExpectedClasses, string Text)[]
        {
            (new TypographyH1 { ChildContent = new Slot("Heading 1") }, "h1", "typography-h1", TypographyH1.Classes, "Heading 1"),
            (new TypographyH2 { ChildContent = new Slot("Heading 2") }, "h2", "typography-h2", TypographyH2.Classes, "Heading 2"),
            (new TypographyH3 { ChildContent = new Slot("Heading 3") }, "h3", "typography-h3", TypographyH3.Classes, "Heading 3"),
            (new TypographyH4 { ChildContent = new Slot("Heading 4") }, "h4", "typography-h4", TypographyH4.Classes, "Heading 4"),
            (new TypographyP { ChildContent = new Slot("Paragraph") }, "p", "typography-p", TypographyP.Classes, "Paragraph"),
            (new TypographyBlockquote { ChildContent = new Slot("Quote") }, "blockquote", "typography-blockquote", TypographyBlockquote.Classes, "Quote"),
            (new TypographyInlineCode { ChildContent = new Slot("dotnet nwui") }, "code", "typography-inline-code", TypographyInlineCode.Classes, "dotnet nwui"),
            (new TypographyLead { ChildContent = new Slot("Lead copy") }, "p", "typography-lead", TypographyLead.Classes, "Lead copy"),
            (new TypographyLarge { ChildContent = new Slot("Large copy") }, "div", "typography-large", TypographyLarge.Classes, "Large copy"),
            (new TypographySmall { ChildContent = new Slot("Small copy") }, "small", "typography-small", TypographySmall.Classes, "Small copy"),
            (new TypographyMuted { ChildContent = new Slot("Muted copy") }, "p", "typography-muted", TypographyMuted.Classes, "Muted copy"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(item.Component);
            var el = view.Find($"[data-slot={item.Slot}]");

            await Assert.That(el.Tag).IsEqualTo(item.Tag);
            await Assert.That(el.Text).IsEqualTo(item.Text);
            await Assert.That(el.GetAttribute("class")).IsEqualTo(item.ExpectedClasses);
        }
    }

    [Test]
    public async Task BlockquoteUsesLogicalBorderAndPaddingForRtlSupport()
    {
        using var view = TestRenderer.Render(new TypographyBlockquote
        {
            ChildContent = new Slot("Logical quote"),
        });

        var quote = view.Find("[data-slot=typography-blockquote]");
        var cls = quote.GetAttribute("class") ?? "";

        await Assert.That(quote.Tag).IsEqualTo("blockquote");
        await Assert.That(cls).Contains("border-s-2");
        await Assert.That(cls).Contains("ps-6");
        await Assert.That(cls).Contains("italic");
        await Assert.That(cls).DoesNotContain("border-l-");
        await Assert.That(cls).DoesNotContain("pl-");
    }

    [Test]
    public async Task CallerAttributesAndClassesForwardToAllElevenComponents()
    {
        var components = new (Component Component, string TestId, string ExtraClass, string BaseToken)[]
        {
            (new TypographyH1 { Attributes = [Attr("data-testid", "t-h1"), Attr("id", "sec-1"), Class("text-primary")], ChildContent = new Slot("H1") }, "t-h1", "text-primary", "text-4xl"),
            (new TypographyH2 { Attributes = [Attr("data-testid", "t-h2"), Class("mt-8")], ChildContent = new Slot("H2") }, "t-h2", "mt-8", "border-b"),
            (new TypographyH3 { Attributes = [Attr("data-testid", "t-h3"), Class("mt-6")], ChildContent = new Slot("H3") }, "t-h3", "mt-6", "text-2xl"),
            (new TypographyH4 { Attributes = [Attr("data-testid", "t-h4"), Class("mt-4")], ChildContent = new Slot("H4") }, "t-h4", "mt-4", "text-xl"),
            (new TypographyP { Attributes = [Attr("data-testid", "t-p"), Class("max-w-prose")], ChildContent = new Slot("P") }, "t-p", "max-w-prose", "leading-7"),
            (new TypographyBlockquote { Attributes = [Attr("data-testid", "t-bq"), Class("text-muted-foreground")], ChildContent = new Slot("BQ") }, "t-bq", "text-muted-foreground", "border-s-2"),
            (new TypographyInlineCode { Attributes = [Attr("data-testid", "t-code"), Class("text-primary")], ChildContent = new Slot("C") }, "t-code", "text-primary", "font-mono"),
            (new TypographyLead { Attributes = [Attr("data-testid", "t-lead"), Class("mt-2")], ChildContent = new Slot("Lead") }, "t-lead", "mt-2", "text-xl"),
            (new TypographyLarge { Attributes = [Attr("data-testid", "t-large"), Class("tracking-tight")], ChildContent = new Slot("Large") }, "t-large", "tracking-tight", "text-lg"),
            (new TypographySmall { Attributes = [Attr("data-testid", "t-small"), Class("uppercase")], ChildContent = new Slot("Small") }, "t-small", "uppercase", "leading-none"),
            (new TypographyMuted { Attributes = [Attr("data-testid", "t-muted"), Class("mt-1")], ChildContent = new Slot("Muted") }, "t-muted", "mt-1", "text-muted-foreground"),
        };

        foreach (var item in components)
        {
            using var view = TestRenderer.Render(item.Component);
            var el = view.Find($"[data-testid={item.TestId}]");
            var cls = el.GetAttribute("class") ?? "";

            await Assert.That(cls).Contains(item.ExtraClass);
            await Assert.That(cls).Contains(item.BaseToken);
            if (item.TestId == "t-h1")
            {
                await Assert.That(el.GetAttribute("id")).IsEqualTo("sec-1");
            }
        }
    }

    [Test]
    public async Task ComposedArticleRendersInlineCodeInsideParagraphCleanly()
    {
        using var view = TestRenderer.Render(new ArticleHost());

        await Assert.That(view.Find("[data-slot=typography-h1]").Text).IsEqualTo("Guide");
        await Assert.That(view.Find("[data-slot=typography-inline-code]").Text).IsEqualTo("NwUi");
        await Assert.That(view.Find("[data-slot=typography-p]").Text).Contains("NwUi");
        await Assert.That(view.Find("[data-slot=typography-blockquote]").Text).IsEqualTo("Ship less JavaScript.");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new ArticleHost().Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=typography-h1]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=typography-blockquote]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=typography-inline-code]").Count).IsEqualTo(1);

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=typography-h1]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=typography-blockquote]").Count).IsEqualTo(0);
        }
    }

    private sealed class ArticleHost : Component
    {
        protected override Node Build() => Div(
            new TypographyH1 { ChildContent = new Slot("Guide") },
            new TypographyP
            {
                ChildContent = new Slot(() => Spread(
                    Text("Built with "),
                    new TypographyInlineCode { ChildContent = new Slot("NwUi") },
                    Text("."))),
            },
            new TypographyBlockquote { ChildContent = new Slot("Ship less JavaScript.") });
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
